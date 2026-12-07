using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float PlayerMoveSpeed;
    public float PlayerFireRate;
    private bool HaveShield;
    private float timeHomingProjectile;
    private float timeTripleProjectile;

    private Rigidbody2D _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
