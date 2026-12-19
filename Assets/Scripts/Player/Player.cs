using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public HealthBase healthBase;
    public Transform visual;

    [Header("Speed Setup")]
    public float speed = 14f;
    public float speedRun = 24f;
    public float forceJump = 34f;
    public float friction = 80f;

    [Header("Animation Setup")]
    public Animator animator;
    public string boolRun = "Run";

    private float _currentSpeed;
    private ContactFilter2D _groundFilter;

    private void Awake()
    {
        // So conta como chao o que estiver embaixo do personagem
        _groundFilter.SetNormalAngle(45f, 135f);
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
        _currentSpeed = Keyboard.current.shiftKey.isPressed ? speedRun : speed;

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
            velocity.x = Mathf.MoveTowards(velocity.x, 0, friction * Time.deltaTime);
            isMoving = false;
        }

        myRigidbody.linearVelocity = velocity;
        UpdateAnimation(isMoving);
    }

    private void UpdateAnimation(bool isMoving)
    {
        animator.SetBool(boolRun, isMoving);

        // Com Shift a animacao acelera junto com o personagem
        animator.speed = isMoving ? _currentSpeed / speed : 1f;
    }

    private void HandleJump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && myRigidbody.IsTouching(_groundFilter))
            myRigidbody.linearVelocity = new Vector2(myRigidbody.linearVelocity.x, forceJump);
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
    }
}
