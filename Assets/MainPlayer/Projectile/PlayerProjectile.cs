using System.Collections;
using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    [SerializeField] float ProjectileSpeed;
    [SerializeField] float TimeToDie;

    private Rigidbody2D _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        StartCoroutine(Autodestroy());
    }

    // Update is called once per frame
    void Update()
    {
        _rb.linearVelocity = Vector2.up * ProjectileSpeed;
    }

    IEnumerator Autodestroy()
    {
        yield return new WaitForSeconds(TimeToDie);
        Destroy(this.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("BordeEnemy")) Destroy(this.gameObject);
    }
}
