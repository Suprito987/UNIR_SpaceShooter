using UnityEngine;

public class PowerUp : MonoBehaviour
{
    [SerializeField] float PowerUpSpeed;

    void Update()
    {
        this.transform.position += Vector3.down * PowerUpSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Destroy(this.gameObject, 0.05f);
        }
        if (collision.CompareTag("BordeEnemy")) Destroy(this.gameObject);
    }
}
