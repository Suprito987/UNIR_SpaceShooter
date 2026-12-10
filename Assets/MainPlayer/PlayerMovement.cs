using NUnit.Framework.Constraints;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] InputActionReference inputMove;
    [SerializeField] InputActionReference inputFire;
    [SerializeField] InputActionReference inputBomb;

    [SerializeField] GameObject ShootProjectile;
    [SerializeField] GameObject HomingProjectile;

    public float PlayerMoveSpeed;
    public float PlayerFireRate;
    private bool HaveShield;
    private float timeHomingProjectile;
    private float timeTripleProjectile;

    [SerializeField] float DurationTripleShot;
    [SerializeField] float DurationHomingShot;

    private Rigidbody2D _rb;
    private Animator _anim;
    private AudioSource _audio;
    private float timeToFire;

    public int health;
    private TMP_Text textHealth;
    [SerializeField] float immuneTime;
    private float timeLeftImmunity;

    [SerializeField] GameObject PlayerShield;
    [SerializeField] GameObject PlayerCannon;

    public int PlayerLevel;
    public int PlayerEXP;
    private UnityEngine.UI.Slider SliderEXP;
    private TMP_Text TextLevel;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>();
        _audio = GetComponent<AudioSource>();
        timeToFire = 0;
        timeLeftImmunity = 0;
        
        if (SceneManager.GetActiveScene().name == "Level1")
        {
            textHealth = GameObject.Find("TextHealth").GetComponent<TMP_Text>();
            textHealth.text = health.ToString();

            SliderEXP = GameObject.Find("PlayerSlider").GetComponent<UnityEngine.UI.Slider>();
            TextLevel = GameObject.Find("TextLevel").GetComponent<TMP_Text>();
        }

        PlayerLevel = 1;
        PlayerEXP = 0;
    }

    // Update is called once per frame
    void Update()
    {
        _rb.linearVelocity = rawMovement * PlayerMoveSpeed;
        if (!Mathf.Approximately(_rb.linearVelocityX, 0f)) transform.localScale = new Vector3(Mathf.Sign(-_rb.linearVelocityX), 1f, 1f);

        timeToFire += Time.deltaTime;
        timeLeftImmunity -= Time.deltaTime;
        timeTripleProjectile -= Time.deltaTime;
        timeHomingProjectile -= Time.deltaTime;

        if (mustShot && timeToFire > PlayerFireRate) // No es para nada la mejor forma de combinar powerups, pero al ser pocos me sirve :P
        {
            if (timeHomingProjectile > 0)
            {
                Instantiate(HomingProjectile, PlayerCannon.transform.position, this.transform.rotation);
                _audio.Play();
                if (timeTripleProjectile > 0)
                {
                    Instantiate(HomingProjectile, PlayerCannon.transform.position + new Vector3(-0.2f, 0, 0), this.transform.rotation);
                    Instantiate(HomingProjectile, PlayerCannon.transform.position + new Vector3(0.2f, 0, 0), this.transform.rotation);
                }
                timeToFire = 0;
            }
            else
            {
                Instantiate(ShootProjectile, PlayerCannon.transform.position, this.transform.rotation);
                _audio.Play();
                if (timeTripleProjectile > 0)
                {
                    Instantiate(ShootProjectile, PlayerCannon.transform.position + new Vector3(-0.2f, 0, 0), this.transform.rotation);
                    Instantiate(ShootProjectile, PlayerCannon.transform.position + new Vector3(0.2f, 0, 0), this.transform.rotation);
                }
                timeToFire = 0;
            }
        }
        _anim.SetBool("Recovering", timeLeftImmunity > 0);
        _anim.SetBool("HorizontalMove", _rb.linearVelocityX > 0.1 || _rb.linearVelocityX < -0.1);
    }

    public void GetEXP(int exp)
    {
        PlayerEXP += exp;
        if (PlayerEXP > PlayerLevel * 10)
        {
            LevelUp();
        }
        SliderEXP.value = PlayerEXP;
    }

    private void LevelUp()
    {
        PlayerEXP = 0;
        PlayerLevel += 1;
        PlayerFireRate *= 0.95f;
        SliderEXP.maxValue = PlayerLevel * 10;
        TextLevel.text = PlayerLevel.ToString();
    }

    private void Awake()
    {
        // Play LESS GOO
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
        inputFire.action.canceled += OnFire;

        //inputBomb.action.started += OnBomb;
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
        if (ctx.phase.ToString() == "Started") // Estoy seguro de que esta no es la manera óptima de hacer esto :P
        {
            mustShot = true;
        }
        if (ctx.phase.ToString() == "Canceled")
        {
            mustShot = false;
        }
    }

    private void OnBomb(InputAction.CallbackContext ctx)
    {
        //Debug.Log($"Bomb {ctx.action} - {ctx.phase}");
        //throw new NotImplementedException();
        // Molaría un poder especial recargable o un power-up que te diera un uso de ataque especial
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
        inputFire.action.canceled -= OnFire;

        //inputBomb.action.started -= OnBomb;
        //inputBomb.action.performed -= OnBomb;
        //inputBomb.action.canceled -= OnBomb;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if ((collision.CompareTag("Enemy") || collision.CompareTag("EnemyProjectile")) && timeLeftImmunity < 0)
        {
            if (HaveShield)
            {
                HaveShield = false;
                PlayerShield.transform.GetComponent<SpriteRenderer>().enabled = false;
                timeLeftImmunity = immuneTime / 2;
            }
            else
            {
                health -= 1;
                textHealth.text = health.ToString();
                timeLeftImmunity = immuneTime;
                if (health < 1)
                {
                    // Gameover
                }
            }
        }
        if (collision.CompareTag("PU_Shield"))
        {
            HaveShield = true;
            PlayerShield.transform.GetComponent<SpriteRenderer>().enabled = true;
        }
        if (collision.CompareTag("PU_TripleShot"))
        {
            timeTripleProjectile = DurationTripleShot;
        }
        if (collision.CompareTag("PU_HomingShot"))
        {
            timeHomingProjectile = DurationHomingShot;
        }
    }
}
