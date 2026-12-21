using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public HealthBase healthBase;
    public Transform visual;

    [Header("Setup")]
    public SOPlayerSetup soPlayerSetup;
    public Animator animator;

    [Header("Jump Collision Check")]
    public Collider2D playerCollider;
    public float spaceToGround = 0.1f;

    [Header("VFX")]
    public ParticleSystem jumpVFX;

    [Header("Sounds")]
    public AudioSource jumpSound;

    [Header("UI")]
    public GameObject uiEndGame;

    private float _currentSpeed;
    private float _distToGround;

    private void Awake()
    {
        // Distancia do meio do personagem ate o pe
        _distToGround = playerCollider.bounds.extents.y;
        healthBase.OnKill += OnPlayerKill;
    }

    private void OnDestroy()
    {
        healthBase.OnKill -= OnPlayerKill;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        HandleJump();
        HandleMovement();
    }

    private void HandleMovement()
    {
        // Segurar Shift faz o personagem correr
        _currentSpeed = Keyboard.current.shiftKey.isPressed ? soPlayerSetup.speedRun : soPlayerSetup.speed;

        Vector2 velocity = myRigidbody.linearVelocity;
        bool isMoving = true;

        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
        {
            velocity.x = -_currentSpeed;
            Flip(-1);
        }
        else if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
        {
            velocity.x = _currentSpeed;
            Flip(1);
        }
        else
        {
            // Sem tecla apertada, a friccao diminui a velocidade ate parar
            float friction = soPlayerSetup.friction * Time.deltaTime;

            if (velocity.x > friction)
                velocity.x -= friction;
            else if (velocity.x < -friction)
                velocity.x += friction;
            else
                velocity.x = 0;

            isMoving = false;
        }

        myRigidbody.linearVelocity = velocity;
        UpdateAnimation(isMoving);
    }

    private void UpdateAnimation(bool isMoving)
    {
        animator.SetBool(soPlayerSetup.boolRun, isMoving);

        // Com Shift a animacao acelera junto com o personagem
        animator.speed = isMoving ? _currentSpeed / soPlayerSetup.speed : 1f;
    }

    // Dispara um raio para baixo: se bater em algo, o personagem esta no chao
    private bool IsGrounded()
    {
        return Physics2D.Raycast(playerCollider.bounds.center, Vector2.down, _distToGround + spaceToGround);
    }

    private void HandleJump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && IsGrounded())
        {
            myRigidbody.linearVelocity = new Vector2(myRigidbody.linearVelocity.x, soPlayerSetup.forceJump);
            PlayJumpVFX();

            // Toca o som do pulo
            if (jumpSound != null)
                jumpSound.Play();
        }
    }

    private void PlayJumpVFX()
    {
        if (jumpVFX != null)
            jumpVFX.Play();
    }

    private void Flip(int direction)
    {
        Vector3 scale = visual.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        visual.localScale = scale;
    }

    private void OnPlayerKill()
    {
        // Morto nao se mexe mais
        myRigidbody.linearVelocity = Vector2.zero;
        UpdateAnimation(false);
        enabled = false;

        // Mostra a tela de fim de jogo
        if (uiEndGame != null)
            uiEndGame.SetActive(true);
    }
}