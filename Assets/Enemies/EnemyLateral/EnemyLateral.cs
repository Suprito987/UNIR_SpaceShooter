using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.ParticleSystem;

public class EnemyLateral : MonoBehaviour
{
    [SerializeField] float EnemyMovementSpeed;
    [SerializeField] float EnemyFireRate;
    [SerializeField] GameObject EnemyLateralProjectile;

    private Transform TopLine;

    private float timeToFire;

    private Rigidbody2D _rb;

    private int direction;
    private Vector3 CornerLeft;
    private Vector3 CornerRight;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        timeToFire = 0;

        TopLine = GameObject.Find("TopLine").transform;

        direction = -1;
        CornerLeft = new Vector3(TopLine.transform.position.x, TopLine.transform.position.y, 0f);
        CornerRight = new Vector3(-TopLine.transform.position.x, TopLine.transform.position.y, 0f);
    }

    void Update()
    {
        if (this.transform.position.y > TopLine.position.y)
        {
            _rb.linearVelocity = Vector2.down * EnemyMovementSpeed;
        }
        else
        {
            _rb.linearVelocity = Vector2.right * direction * EnemyMovementSpeed;
            if ((direction == 1 && this.transform.position.x > CornerRight.x) || (direction == -1 && this.transform.position.x < CornerLeft.x))
            {
                direction = -direction;
            }
        }


        timeToFire += Time.deltaTime;
        if (timeToFire > EnemyFireRate)
        {
            Instantiate(EnemyLateralProjectile, this.transform.position, Quaternion.identity);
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
    }
}
