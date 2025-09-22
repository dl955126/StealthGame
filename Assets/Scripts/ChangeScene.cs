using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{

    public void OnRestart()
    {
        Debug.Log("Button Click");
        SceneManager.LoadScene("Level01");
    }
}
