using System.Collections;
using UnityEngine;

public class HomingProjectile : MonoBehaviour
{
    [SerializeField] float ProjectileSpeed;
    [SerializeField] float ProjectileHomingGrade;
    [SerializeField] float TimeToDie;

    private Rigidbody2D _rb;

    public bool attackPlayer;
    private Transform objective;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        StartCoroutine(Autodestroy());

        FindObjective();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //_rb.linearVelocity = Vector2.up * ProjectileSpeed;
        try
        {
            Vector2 direction = (Vector2)objective.position - _rb.position;

            direction.Normalize();

            float rotateAmount = Vector3.Cross(direction, transform.up).z;

            _rb.angularVelocity = -rotateAmount * ProjectileHomingGrade;
            _rb.linearVelocity = transform.up * ProjectileSpeed;
        }
        catch (MissingReferenceException e)
        {
            FindObjective();
        }
    }

    IEnumerator Autodestroy()
    {
        yield return new WaitForSeconds(TimeToDie);
        Destroy(this.gameObject);
    }

    private void FindObjective()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length > 0)
        {
            GameObject possibleObjective = enemies[0];
            float distanceToEnemy = Vector3.Distance(possibleObjective.transform.position, this.transform.position);
            for (int i = 0; i < enemies.Length; i++)
            {
                if (Vector3.Distance(enemies[i].transform.position, this.transform.position) < distanceToEnemy)
                {
                    distanceToEnemy = Vector3.Distance(enemies[i].transform.position, this.transform.position);
                    possibleObjective = enemies[i];
                }
            }
            objective = possibleObjective.transform;
        }
        else objective = GameObject.Find("EnemySpawner").transform;
    }
}
