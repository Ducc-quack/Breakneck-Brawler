using System.Threading.Tasks;
using UnityEngine;

public class playerController : MonoBehaviour
{
    public Shooting shooting;
    public Camera playerCamera;
    public float walkSpeed;
    public float dashSpeed;
    public float Speed;
    public bool isDashing;
    public float dashLength = 0.75f;
    public float dashCooldown = 0.5f;
    public float currentDashCooldown;
    public KeyCode dashKey = KeyCode.LeftShift;
    public int energyCost;
    public energyManager energyManager;
    private Vector3 movement;
    private Vector3 mousePos;
    private Vector3 dashDirection;
    public Rigidbody rb;
    public bool isThrown;
    public int thrownDamage;
    public float wallBounceForce;
    public float wallRecoveryTime;
    public playerHealthManager playerHealthManager;
    public Animator animator;

    void Start()
    {
        shooting = GetComponent<Shooting>();
        animator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    async Task Update()
    {
        if (shooting.isCharging || isThrown)
        {
            animator.SetBool("isWalking", false);
            animator.SetBool("isDashing", false); 
            return;
        }
        currentDashCooldown -= Time.deltaTime;

        if (Input.GetKeyDown(dashKey) && !isDashing && currentDashCooldown <= 0 && energyManager.currentEnergy > energyCost)
        {
            dashDirection = movement.sqrMagnitude > 0.01f ? movement : transform.forward;
            animator.SetBool("isDashing", true);
            isDashing = true;
            await Awaitable.WaitForSecondsAsync(dashLength);
            isDashing = false;
            animator.SetBool("isDashing", false);
            energyManager.LoseEnergy(energyCost);
            currentDashCooldown = dashCooldown;
        }

        if (isDashing)
        {
            Speed = dashSpeed;
        }
        else
        {
            Speed = walkSpeed;
        }

        Vector3 scaledMouse = Input.mousePosition;
        scaledMouse.x = Input.mousePosition.x / Screen.width * playerCamera.targetTexture.width;
        scaledMouse.y = Input.mousePosition.y / Screen.height * playerCamera.targetTexture.height;

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.z = Input.GetAxisRaw("Vertical");
        movement.Normalize();

        bool isWalking = movement.sqrMagnitude > 0.01f && !isDashing;
        animator.SetBool("isWalking", isWalking);
        Plane floor = new Plane (Vector3.up, transform.position);
        Ray cameraRay = playerCamera.ScreenPointToRay(scaledMouse);
        if (floor.Raycast(cameraRay, out float hitDistance))
        {
            mousePos = cameraRay.GetPoint(hitDistance);
        }
    }

    void FixedUpdate()
    {
        if (shooting.isCharging)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            return;
        }
        if (isThrown == true) return;
        Vector3 moveDirection = isDashing ? dashDirection : movement;
        rb.linearVelocity = new Vector3(moveDirection.x * Speed, rb.linearVelocity.y, moveDirection.z * Speed);

        Vector3 lookDirection = isDashing  ? dashDirection : (mousePos - transform.position);
        lookDirection.y = 0f;

        if (lookDirection.sqrMagnitude > 0.001f)
        {
            float targetYAngle = Quaternion.LookRotation(lookDirection).eulerAngles.y;
            rb.MoveRotation(Quaternion.Euler(0f, targetYAngle, 0f));
        }
    }

     async Task OnCollisionEnter(Collision collision)
    {
        if (isThrown == true && collision.gameObject.CompareTag("Wall"))
        {
            Vector3 wallNormal = collision.contacts[0].normal;
            wallNormal.y = 0f;
            wallNormal.Normalize();
            playerHealthManager.playerTakeDamage(thrownDamage);
            rb.linearVelocity = Vector3.zero;
            rb.AddForce(wallNormal * wallBounceForce, ForceMode.Impulse);

            await Awaitable.WaitForSecondsAsync(wallRecoveryTime);
            isThrown = false;
            
        }
    }   
}
