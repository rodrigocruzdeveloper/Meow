using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Move Settings")]
    [SerializeField] private float speed;

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce;
    [SerializeField] private float localGravity;
    [SerializeField] private float jumpTime;
    [SerializeField] private Transform sensorGround;
    [SerializeField] private Vector3 sensorSize;
    [SerializeField] private LayerMask layerGround;
    
    private float currentJumpTime;
    private float movement;

    private Rigidbody2D rigidbody2D;

    private void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }


    void Start()
    {        
        rigidbody2D.gravityScale = localGravity;    
    }

    
    void Update()
    {
        Jump();
        Move();
    }

    private void FixedUpdate()
    {
        OnJump();
        OnGround();
        OnMove();
        Attack();
    }

    // -- MOVEMENT

    void Move()
    {
        movement = Input.GetAxisRaw("Horizontal") * speed;

        if(movement > 0)
        {
            transform.eulerAngles = new Vector2(0, 0);
        }
        else if(movement < 0)
        {
            transform.eulerAngles = new Vector2(0, 180);
        }

    }

    void OnMove()
    {
        rigidbody2D.linearVelocity = new Vector2(movement, rigidbody2D.linearVelocityY);
    }


    // -- JUMP

    void Jump()
    {
        if (Input.GetButtonDown("Jump") && OnGround() == true)
        {
            currentJumpTime = jumpTime;
        }
        else if (Input.GetButton("Jump") && currentJumpTime > 0)
        {
            currentJumpTime -= Time.deltaTime;
        }
        else if (Input.GetButtonUp("Jump"))
        {
            currentJumpTime = 0;
        }
    }

    void OnJump()
    {
        if (currentJumpTime > 0)
        {
            rigidbody2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }


    // -- SENSOR GROUND

    bool OnGround()
    {
        return Physics2D.OverlapBox(sensorGround.position, sensorSize, 0, layerGround);
    }


    // -- GIZMOS

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawCube(sensorGround.position, sensorSize);
    }

    // -- ENCAPSULAMENTOS

    public int Movement()
    {
        return (int)movement;
    }

    public bool Grounded()
    {
        return OnGround();
    }
        
    public bool Attack()
    {
        return Input.GetButtonDown("Fire1");
    }
}
