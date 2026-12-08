using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] InputActionReference inputMove;
    [SerializeField] InputActionReference inputFire;
    [SerializeField] InputActionReference inputBomb;

    [SerializeField] GameObject ShootProjectile;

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
        _rb.linearVelocity = rawMovement * PlayerMoveSpeed;

        if (mustShot)
        {
            Instantiate(ShootProjectile, this.transform.position, this.transform.rotation);
            mustShot = false;
        }
    }

    private void Awake()
    {
    }

    private void OnEnable()
    {
        inputMove.action.Enable();
        inputFire.action.Enable();
        inputBomb.action.Enable();

        inputMove.action.started += OnMove;
        inputMove.action.performed += OnMove;
        inputMove.action.canceled += OnMove;

        inputFire.action.started += OnFire;
        //inputFire.action.performed += OnFire;
        //inputFire.action.canceled += OnFire;

        inputBomb.action.started += OnBomb;
        //inputBomb.action.performed += OnBomb;
        //inputBomb.action.canceled += OnBomb;
    }

    private Vector2 rawMovement;
    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.action.ReadValue<Vector2>();
        //Debug.Log($"Move {ctx.action} - {ctx.phase}");
        //throw new NotImplementedException();
    }

    private bool mustShot = false;
    private void OnFire(InputAction.CallbackContext ctx)
    {
        mustShot = true;
        //Debug.Log($"Fire {ctx.action} - {ctx.phase}");
        //throw new NotImplementedException();
    }

    private void OnBomb(InputAction.CallbackContext ctx)
    {
        Debug.Log($"Bomb {ctx.action} - {ctx.phase}");
        //throw new NotImplementedException();
    }

    private void OnDisable()
    {
        inputMove.action.Disable();
        inputFire.action.Disable();
        inputBomb.action.Disable();

        inputMove.action.started -= OnMove;
        inputMove.action.performed -= OnMove;
        inputMove.action.canceled -= OnMove;

        inputFire.action.started -= OnFire;
        //inputFire.action.performed -= OnFire;
        //inputFire.action.canceled -= OnFire;

        inputBomb.action.started -= OnBomb;
        //inputBomb.action.performed -= OnBomb;
        //inputBomb.action.canceled -= OnBomb;
    }
}
