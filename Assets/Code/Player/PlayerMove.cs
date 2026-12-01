using Code.Core;
using Code.Core.Controls;
using Code.GameSession;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class PlayerMove : MonoBehaviour
{
    private GameSessionContext _context;
    private Service _service;
    
    public float speed = 4f;
    Animator anim;
    Rigidbody2D rb;
    InputActionMap controls;
    Vector2 input;
    Vector2 lastDirection = Vector2.down;
    
    static readonly int MovingHash = Animator.StringToHash("Moving");
    static readonly int MoveXHash = Animator.StringToHash("MoveX");
    static readonly int MoveYHash = Animator.StringToHash("MoveY");

    public void Initialize(GameSessionContext gsc)
    {
        _context = gsc;
        _service = _context.Service;
        controls = _service.Get<InputModeController>().GameplayControls;
    }
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }
    
    void Update()
    {
        input = controls.FindAction("Move").ReadValue<Vector2>();

        bool dial = false;
        if (input.x != 0 && input.y != 0) dial = true;
        input.Normalize();
        
        bool moving = input != Vector2.zero;
        if (moving) lastDirection = input;
        anim.SetBool(MovingHash, moving);
        anim.SetFloat(MoveXHash, input.x);
        anim.SetFloat(MoveYHash, dial ? 0f : input.y);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = input * speed;
    }
}
