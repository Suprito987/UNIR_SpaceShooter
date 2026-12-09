using UnityEngine;
using UnityEngine.Rendering;

public class EnemyBase : MonoBehaviour
{
    [SerializeField] float EnemyMovementSpeed;
    [SerializeField] float EnemyFireRate;
    [SerializeField] GameObject EnemyBaseProjectile;

    private float timeToFire;

    private Rigidbody2D _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        timeToFire = 0;
    }

    void Update()
    {
        _rb.linearVelocity = Vector2.down * EnemyMovementSpeed;

        timeToFire += Time.deltaTime;
        if (timeToFire > EnemyFireRate)
        {
            Instantiate(EnemyBaseProjectile, this.transform.position, Quaternion.identity);
            timeToFire = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerProyectil"))
        {
            Destroy(collision.gameObject);
            Destroy(this.gameObject);
        }
        if (collision.CompareTag("BordeEnemy")) Destroy(this.gameObject);
    }
}
