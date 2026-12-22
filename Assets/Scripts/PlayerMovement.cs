using UnityEngine;
using UnityEngine.InputSystem;
using FishNet.Object;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : NetworkBehaviour
{
    [HideInInspector] public bool finished;
    
    public float FallDistance = 4f;
    private Vector2 lastPosition;
    private float highestY;
    
    public float moveSpeed = 5.6f;
    public float jumpForce = 9.45f;
    public float MinX = -1f;
    public float MaxX = 1f;
    private Rigidbody2D rb;
    private float horizontalInput;
    private float lastSentInput = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    
    public override void OnStartServer()
    {
        base.OnStartServer();
        lastPosition = transform.position;
        highestY = transform.position.y;
    }
    
    public override void OnStartClient()
    {
        base.OnStartClient();
        if (!IsServerInitialized)
            rb.bodyType = RigidbodyType2D.Kinematic;

        if (IsOwner)
        {
            var camFollow = FindFirstObjectByType<CameraFollow>();
            if (camFollow != null)
                camFollow.target = transform;
        }
    } 
    
    private void Update()
    {
        if (!IsOwner)
            return;

        if (Keyboard.current == null)
            return;

        float input = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            input = -1f;
        }

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            input = 1f;
        }

        if (!Mathf.Approximately(input, lastSentInput))
        {
            lastSentInput = input;
            SetInputServerRpc(input);
        }
    }

    [ServerRpc]
    private void SetInputServerRpc(float input)
    {
        horizontalInput = Mathf.Clamp(input, -1f, 1f);
    }

    private void FixedUpdate()
    {
        if (!IsServerInitialized) return;

        bool roundOver = RoundManager.Instance != null && RoundManager.Instance.RoundOver.Value;
        
        if (finished || roundOver)
        {
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0f;
            return;
        }
        
        if (!IsServerInitialized)
            return;
        
        if (RoundManager.Instance != null && RoundManager.Instance.RoundOver.Value)
        {
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0f;
            return;
        }

        rb.linearVelocity = new Vector2(
            horizontalInput * moveSpeed,
            rb.linearVelocity.y
        );

        float vx = horizontalInput * moveSpeed;
        Vector2 pos = rb.position;

        if ((pos.x <= MinX && vx < 0f) || (pos.x >= MaxX && vx > 0f))
            vx = 0f;

        rb.linearVelocity = new Vector2(vx, rb.linearVelocity.y);
        
        if (pos.x < MinX || pos.x > MaxX)
            rb.position = new Vector2(Mathf.Clamp(pos.x, MinX, MaxX), pos.y);
        
        if (transform.position.y > highestY)
            highestY = transform.position.y;

        if (transform.position.y < highestY - FallDistance)
        {
            PlayerGold gold = GetComponent<PlayerGold>();
            if (gold != null)
                gold.AddGold(-10);
            
            Respawn();
        }
           
    }

    private void Respawn()
    {
        rb.position = lastPosition;
        rb.linearVelocity = Vector2.zero;
        highestY = lastPosition.y;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!IsServerInitialized)
            return;

        if (!collision.gameObject.CompareTag("Platform"))
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f && rb.linearVelocity.y <= 0.1f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                lastPosition = new Vector2(collision.transform.position.x, collision.transform.position.y + 7.5f);

                break;
            }
        }
    }
}