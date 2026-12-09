using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButton : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerProyectil"))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Level1");
        }
    }
}
