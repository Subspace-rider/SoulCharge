using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerControl : MonoBehaviour
{
    public enum PlayerState
    {
        NORMAL,
        EXHAUSTED,
        AIRBORNE
    }
    public PlayerState mystate;
    public bool grounded = true;
    #region private variables
    private float moveSpeed = 8f;
    private float jumpForce = 4f;
    private Rigidbody2D playerRB;
    private Vector2 moveInput;
    private bool canJump = true;
    private bool canDoubleJump = false;
    private float jumpCount = 0;
    private int floorCount = 0;
    private SpriteRenderer playerSprite;
    //private KeyCode leftKey = KeyCode.A;
    //private KeyCode rightKey = KeyCode.D;
    #endregion
    public float Charge = 100;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerSprite = GetComponent<SpriteRenderer>();
        playerRB = GetComponent<Rigidbody2D>();
    }

    public void SwitchState()
    {
        if(Charge <= 0)
        {
            mystate = PlayerState.EXHAUSTED;
        }
        else if(Charge > 0)
        {
            mystate = PlayerState.NORMAL;
        }
        if(grounded == false)
        {
            //floorCount <= 0 &&
            mystate = PlayerState.AIRBORNE;
        }
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
    void FixedUpdate()
    {
        #region Movement
        playerRB.linearVelocity = moveInput * moveSpeed;
        #endregion
    }

    // Update is called once per frame
    void Update()
    {
        #region StateMachine
        SwitchState();
        
        switch (mystate)
        {
            case PlayerState.EXHAUSTED:
                moveSpeed = 1f;
                jumpForce = .1f;
                playerSprite.color = Color.gray;
                break;
            case PlayerState.NORMAL:
                moveSpeed = 8f;
                jumpForce = 4f;
                playerSprite.color = Color.blue;
                break;
            case PlayerState.AIRBORNE:
                //Charge = Charge - 5;
                break;
            
        }
        #endregion
        #region jump/double jump
        if(floorCount > 0 && jumpCount < 1)
        {
            canJump = true;
            canDoubleJump = false;
        }
        else { canJump = false; }


        if(floorCount <= 0 && jumpCount < 2)
        {
            canDoubleJump = true;
        }
        else {canDoubleJump = false; }

        
        if(canJump || canDoubleJump)
        {
            if(Input.GetKeyDown(KeyCode.Space))
            {
                Jump(moveSpeed);
                //jumpSound.PlaySoundEffect1();
                //playeraudio.Play();
            }
        }
        #endregion
            
    }

   
    void Jump(float jumpForce)
    { 
        Vector3 jump = new Vector3(0, jumpForce, 0);
        playerRB.AddForce(jump);
        jumpCount += 1;

    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Floor") || collision.gameObject.CompareTag("Charger"))
        {
            floorCount += 1;
            jumpCount = 0;
        }
        
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        floorCount -= 1;
    }

    void allowJump()
    {
        if (canJump == true)
        {
            if(Input.GetKeyDown(KeyCode.Space))
            {
                jumpCount += 1;
            }
        }
        
        if(jumpCount >= 2)
        {
            canJump = false;
        }
        //Debug.Log("Jump Count: " + jumpCount);
    }
}
