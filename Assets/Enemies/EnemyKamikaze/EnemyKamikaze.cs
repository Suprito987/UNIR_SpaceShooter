using UnityEngine;

public class EnemyKamikaze : MonoBehaviour
{
    [SerializeField] float ProjectileSpeed;
    [SerializeField] float ProjectileHomingGrade;

    private Transform objective;

    private Rigidbody2D _rb;


    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        objective = GameObject.Find("MainPlayer").transform;
    }

    void FixedUpdate()
    {
        Vector2 direction = (Vector2)objective.position - _rb.position;

        direction.Normalize();

        float rotateAmount = Vector3.Cross(direction, transform.up).z;

        _rb.angularVelocity = -rotateAmount * ProjectileHomingGrade;
        _rb.linearVelocity = transform.up * ProjectileSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerProyectil"))
        {
            Destroy(collision.gameObject);
            Destroy(this.gameObject);
        }
        if (collision.CompareTag("BordeEnemy")) Destroy(this.gameObject);
        if (collision.CompareTag("Player")) Destroy(this.gameObject, 0.05f);
    }
}
