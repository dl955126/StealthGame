using UnityEngine;

public class LineOfSight : MonoBehaviour
{
    [SerializeField] Transform playerTarget;
    [SerializeField] Enemy myEnemy;
    [SerializeField] LayerMask enviromentLayer;
    [SerializeField] bool canBeSeenDot;
    [SerializeField] bool canBeSeenTrigger;
    [SerializeField] bool SeesWall;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canBeSeenDot = false;
        canBeSeenTrigger = false;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 directionToTarget = (playerTarget.position - myEnemy.transform.position).normalized;
        Vector3 fowardDirection = myEnemy.transform.forward;

        float dot = Vector3.Dot(fowardDirection, directionToTarget);

        if (dot > 0.6)
        {
            RaycastHit hit;
            if(Physics.Raycast(myEnemy.transform.position, directionToTarget, out hit, 1000, enviromentLayer))
            {
                Debug.Log("Saw a wall");
                SeesWall = true;
            }
            else
            {
                SeesWall = false;
            }
            canBeSeenDot = true;
            Debug.Log("Player is in front of you");
        }
        else
        {
            canBeSeenDot = false;
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<PlayerMovement>())
        {
            canBeSeenTrigger = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.GetComponent<PlayerMovement>())
        {
            canBeSeenTrigger = false;
        }
    }

    public bool GetCanBeSeenTrigger()
    {
        return canBeSeenTrigger;
    }

    public bool GetCanBeSeenDot()
    {
        return canBeSeenDot;
    }

    public bool GetSeesWall()
    {
        return SeesWall;
    }
}
