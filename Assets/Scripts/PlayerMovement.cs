using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    bool isSneaking;
    bool isDead;

    Rigidbody rb;
    Vector3 movementVector;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isSneaking = false;
        isDead = false;
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        //if player collides with enemy is game over
        if (isDead)
        {
            SceneManager.LoadScene("LoseScene");
        }

    }

    public void OnMovement(InputAction.CallbackContext ctx)
    {
        Vector2 inputVector = ctx.ReadValue<Vector2>();
        movementVector = new Vector3(inputVector.x, 0, inputVector.y);


    }

    public void OnSneak(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            isSneaking = true;
        }
        else
        {
            isSneaking = false;
        }
    }

    private void FixedUpdate()
    {
        if (!isSneaking)
        {
            rb.AddForce(movementVector * moveSpeed, ForceMode.Acceleration);
            Debug.Log("player is NOT sneaking");
        }
        else
        {
            //slow down player when sneaking
            rb.AddForce((movementVector * moveSpeed) * 0.6f, ForceMode.Acceleration);
            Debug.Log("Player is SNEAKING");
        }
    }

    public bool isPlayerSneaking()
    {
        return isSneaking;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<Enemy>())
        {
            isDead = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<WinPlatform>())  
        {
            SceneManager.LoadScene("WinScene");
        }

    }
}
