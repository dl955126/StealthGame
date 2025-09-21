using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    PATROL,
    INVESTIGATE,
    PURSUE
}

public class Enemy : MonoBehaviour
{
    [SerializeField] NavMeshAgent myAgent;
    [SerializeField] HearingSense myHearingSense;
    [SerializeField] LineOfSight myLineOfSight;
    [SerializeField] PlayerMovement myPlayer;
    [SerializeField] float enemyMoveSpeed;
    [SerializeField] float timeToSpotThePlayer = 5;
    [SerializeField] float turningSpeed;
    [SerializeField] float pursueRange;
    bool isInvestigating = false;
    float elapsedLerpTime;

    [SerializeField] Transform[] patrolPoints; 
    Transform currentPatrolPoint;
    int patrolPointIndex = 0;

    Rigidbody rb;
    NavMeshPath navPath;
    Queue<Vector3> remainingPoints;
    Vector3 currentTargetPoint;

    [SerializeField] EnemyState currentState;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        navPath = new NavMeshPath();
        remainingPoints = new Queue<Vector3>();

        if (myAgent.CalculatePath(patrolPoints[0].position, navPath))
        {
            Debug.Log("Path found");
            foreach (Vector3 point in navPath.corners)
            {
                remainingPoints.Enqueue(point);
            }

            currentTargetPoint = remainingPoints.Dequeue();
        }

        currentPatrolPoint = patrolPoints[0];
        //myAgent.SetDestination(currentPatrolPoint.position);
        
        currentState = EnemyState.PATROL;

    }

    // Update is called once per frame
    void Update()
    {
        //if player is seen from any state go to pursue
        if(myLineOfSight.GetCanBeSeenTrigger() && myLineOfSight.GetCanBeSeenDot() && !myLineOfSight.GetSeesWall())
        {
            currentState = EnemyState.PURSUE;
        }

        Debug.Log("Current points: " + remainingPoints.Count);
        switch (currentState)
        {
            case EnemyState.PATROL:
                UpdatePatrol();
                break;

            case EnemyState.INVESTIGATE:
                UpdateInvestigate();
                break;

            case EnemyState.PURSUE:
                UpdatePursue();
                break;

        }
        
    }

    private void FixedUpdate()
    {
        if (!isInvestigating)
        {
            rb.linearVelocity = transform.forward * enemyMoveSpeed;
        }
        //if its investigating stop the enemy
        else
        {
            rb.linearVelocity = transform.forward * 0f;
        }
    }

    void UpdatePatrol()
    {
        isInvestigating = false;
        elapsedLerpTime = 0;
        //if player has been heard change state;
        if (myHearingSense.GetHeardPlayer())
        {
            currentState = EnemyState.INVESTIGATE;
        }

        var newFoward = (currentTargetPoint - transform.position).normalized;
        newFoward.y = 0;
        transform.forward = newFoward;


        float distanceToPoint = Vector3.Distance(transform.position, currentTargetPoint);

        if (distanceToPoint < 2)
        {
            if (remainingPoints.Count > 0)
            {
                currentTargetPoint = remainingPoints.Dequeue();
            }
        }

        
        float distanceToPatrolPoint = Vector3.Distance(transform.position, currentPatrolPoint.position);

        if (distanceToPatrolPoint < 1)
        {
            patrolPointIndex++;
            if (patrolPointIndex >= patrolPoints.Length)
            {
                patrolPointIndex = 0;
            }

            currentPatrolPoint = patrolPoints[patrolPointIndex];


            if (myAgent.CalculatePath(currentPatrolPoint.position, navPath))
            {
                clearMovementPath();

                Debug.Log("Path found");
                foreach (Vector3 point in navPath.corners)
                {
                    remainingPoints.Enqueue(point);
                }

                currentTargetPoint = remainingPoints.Dequeue();
            }
            

            //myAgent.SetDestination(currentPatrolPoint.position);
        }
    }

    void UpdateInvestigate()
    {

        timeToSpotThePlayer -= Time.deltaTime;

        //clear q to prevent enemy from continuing to move
        remainingPoints.Clear();

        isInvestigating = true;

        elapsedLerpTime += Time.deltaTime;
        Vector3 currentFoward = transform.forward;

        var newFoward = (myPlayer.transform.position - transform.position).normalized;
        newFoward.y = 0;

        //slowly rotate enemy towards player
        float percentageCompleted = elapsedLerpTime / turningSpeed;
        transform.forward = Vector3.Lerp(currentFoward, newFoward, percentageCompleted);

        if(timeToSpotThePlayer <= 0)
        {   
            timeToSpotThePlayer = 5;
            myHearingSense.ResetHeardPlayer();
            clearMovementPath();

            //force it recalculate path
            if (myAgent.CalculatePath(currentPatrolPoint.position, navPath))
            {

                foreach (Vector3 point in navPath.corners)
                {
                    remainingPoints.Enqueue(point);
                }

                currentTargetPoint = remainingPoints.Dequeue();
            }

            currentState = EnemyState.PATROL;
        }
    }

    void UpdatePursue()
    {

        var newFoward = (myPlayer.transform.position - transform.position).normalized;
        newFoward.y = 0;
        transform.forward = newFoward;

        //create a path towards the player
        if (myAgent.CalculatePath(myPlayer.transform.position, navPath))
        {
            remainingPoints.Clear();

            Debug.Log("Path to player found");
            foreach (Vector3 point in navPath.corners)
            {
                remainingPoints.Enqueue(point);
            }

            currentTargetPoint = remainingPoints.Dequeue();
        }

        //if player is too far return to  investigate state
        float distanceToPlayer = Vector3.Distance(transform.position, myPlayer.transform.position);

        if(distanceToPlayer > pursueRange)
        {
            currentState = EnemyState.INVESTIGATE;

        }

    }

    private void OnDrawGizmos()
    {
        if (navPath == null)
            return;

        Gizmos.color = Color.red;
        foreach(Vector3 node in navPath.corners)
        {
            Gizmos.DrawWireSphere(node, 2);
        }
    }

    void clearMovementPath()
    {
        remainingPoints.Clear();
        currentTargetPoint = transform.position;
    }

   
}
