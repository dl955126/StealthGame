using UnityEngine;

public class HearingSense : MonoBehaviour
{
    [SerializeField] PlayerMovement myPlayer;
    bool heardPlayer = false;
    bool isPlayerSneaking;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        isPlayerSneaking = myPlayer.isPlayerSneaking();

    }

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.gameObject.GetComponent<PlayerMovement>())
        {
            //enemy can only hear player if they are not sneaking
            if (!isPlayerSneaking)
            {
                Debug.Log("Enemy has heard the player");
                heardPlayer = true;
            }
            else
            {
                heardPlayer = false;
            }
        }
    }

    public bool GetHeardPlayer()
    {
        return heardPlayer;
    }

    public void ResetHeardPlayer()
    {
        heardPlayer = false;
    }

}
