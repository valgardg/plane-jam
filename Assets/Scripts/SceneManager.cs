using UnityEngine;
using UnityEngine.SceneManagement;

public class Restarthandler : MonoBehaviour
{
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}