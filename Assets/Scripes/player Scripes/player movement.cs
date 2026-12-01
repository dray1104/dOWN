using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class playermovement : MonoBehaviour
{

    [Header("Player Movement Settings")]
    public Rigidbody rb;
    public BoxCollider JumpBC;
    public Vector3 input;
    [Header("Player dash Settings")]
    public bool dashcooldown = false;
    public float playerRotationRight = 90f;
    public float jumpForce = 5;
    public float jumpCutMultiplier = 0.5f;
    public float dashspeed = 30f;
    public int health = 4;
    public int maxhealth = 4;
    [Header("Player animation Settings")]
    private int walking;
    [Header("Player Audio Settings")]
    [Header("Player UI Settings")]
    public GameObject pauseMenu;
    public GameObject ShootingArm;
    private pauseMenu pauseMenuScript;
    [Header("Player Ability1 Settings")]
    public bool abilityBeingUsed1 = false;
    public Slot abilitySlot;
    [Header("Player Ability2 Settings")]
    public Slot abilitySlot2;
    public Slot abilitySlot3;
    public Slot abilitySlot4;
    private float turnSmoothVelocity;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        walking = Animator.StringToHash("walking");
        pauseMenuScript = pauseMenu.GetComponent<pauseMenu>();
                 
    }
    void Update()
    {
      
        Movement();
        Jump();
        Debug.DrawLine(transform.position,transform.TransformDirection(Vector3.down) * 1.5f, Color.red);
        if(IsGrounded() && Player.State == "airborne")
        {
            Player.State = "idle";
            Player.PlayerAnim.SetInteger("Jumping", 0);
        }else if(!IsGrounded() && Player.State == "idle")
        {
            Player.State = "airborne";
            Player.PlayerAnim.SetInteger("Jumping", 1);
        }
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
    
    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space)&& IsGrounded())
        {

            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            Player.PlayerAnim.SetInteger("Jumping", 1);
            Player.State = "airborne";

        }
        if (Input.GetKeyUp(KeyCode.Space)&& rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier, rb.linearVelocity.z);
        }
        
    }
    void Movement()
    {
        input.x = Input.GetAxisRaw("Horizontal");
        input.z = Input.GetAxisRaw("Vertical");
        input = new Vector3(input.x, 0f, input.z);
        input = input.normalized;
        if( input.magnitude > 0.1f)
        {
            float targetAngle = Mathf.Atan2(input.x, input.z) * Mathf.Rad2Deg + Player.PlayerCam.eulerAngles.y;
            

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            transform.Translate(moveDir.normalized * Player.speed * Time.deltaTime, Space.World);
        }
        if( input != Vector3.zero && Player.State == "idle"){
            Player.PlayerAnim.SetInteger("walking", 1);
            
        }else{
            Player.PlayerAnim.SetInteger("walking", 0);
           
        }
        
    }
    /// <summary>
    /// Called after all Update functions have been called.
    /// </summary>
    
    public bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.5f);
    }

   
}
       

