using UnityEngine;
using UnityEngine.Rendering;

public class EnemyBase : MonoBehaviour
{
    [SerializeField] float EnemyMovementSpeed;
    [SerializeField] float EnemyFireRate;
    [SerializeField] GameObject EnemyBaseProjectile;

    [SerializeField] GameObject PU_Shield;
    [SerializeField] GameObject PU_TripleShot;
    [SerializeField] GameObject PU_HomingShot;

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
            GameObject.Find("MainPlayer").GetComponent<PlayerMovement>().GetEXP(1);

            if (Random.Range(1, 10) == 5)
            {
                int PU_Select = Random.Range(1, 4);
                GameObject PU_Spawn;
                if (PU_Select == 1) { PU_Spawn = PU_Shield; }
                else if (PU_Select == 2) PU_Spawn = PU_TripleShot;
                else PU_Spawn = PU_HomingShot;
                Instantiate(PU_Spawn, this.transform.position, Quaternion.identity);
            }

            Destroy(this.gameObject);
        }
        if (collision.CompareTag("BordeEnemy")) Destroy(this.gameObject);
    }
}
