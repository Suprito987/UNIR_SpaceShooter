using UnityEngine;

public class EnemyKamikaze : MonoBehaviour
{
    [SerializeField] float ProjectileSpeed;
    [SerializeField] float ProjectileHomingGrade;

    [SerializeField] GameObject PU_Shield;
    [SerializeField] GameObject PU_TripleShot;
    [SerializeField] GameObject PU_HomingShot;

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
            GameObject.Find("MainPlayer").GetComponent<PlayerMovement>().GetEXP(2);

            if (Random.Range(1,6) == 5)
            {
                int PU_Select = Random.Range(1, 6);
                GameObject PU_Spawn;
                if (PU_Select == 1) { PU_Spawn = PU_Shield; }
                else if (PU_Select == 2) PU_Spawn = PU_TripleShot;
                else PU_Spawn = PU_HomingShot;
                Instantiate(PU_Spawn, this.transform.position, Quaternion.identity);
            }

            Destroy(this.gameObject);
        }
        if (collision.CompareTag("BordeEnemy")) Destroy(this.gameObject);
        if (collision.CompareTag("Player")) Destroy(this.gameObject, 0.05f);
    }
}
