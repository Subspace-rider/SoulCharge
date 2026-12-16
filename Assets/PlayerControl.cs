using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerControl : MonoBehaviour
{
    //public static PlayerControl Instance;
    public bool grounded = true;
    #region private variables
    private float moveSpeed = 8f;
    private float jumpForce = 4f;
    private Rigidbody2D playerRB;
    //private Vector2 moveInput;
    private bool canJump = true;
    private bool canDoubleJump = false;
    private float jumpCount = 0;
    private int floorCount = 0;
    private SpriteRenderer playerSprite;
    //private KeyCode leftKey = KeyCode.A;
    //private KeyCode rightKey = KeyCode.D;
    #endregion
    public float Charge = 100;

    public void Awake()
    {
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerSprite = GetComponent<SpriteRenderer>();
        playerRB = GetComponent<Rigidbody2D>();
    }

    
    void FixedUpdate()
    {
        #region Movement
        //playerRB.linearVelocity = moveInput * moveSpeed;
        #endregion
    }

    // Update is called once per frame
    void Update()
    {
        
            
    }

   
    
}
