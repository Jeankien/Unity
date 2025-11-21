using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimation : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float rotationSpeed = 10f;

    public Transform gun;
    private Vector3 DefaultGunPos;
    public int i;

    private Animator anim;
    public InputActionReference MoveAction;
    public InputActionReference ShootAction;

    public GameObject bulletPrefab;
    public GameObject spawnpoint;
    public Camera cam;
    public float fireRate = 0.2f;
    private float nextFireTime = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        HandleShooting();
    }

    void HandleMovement()
    {
        Vector2 moveInput = MoveAction.action.ReadValue<Vector2>();

        // If ANY movement is happening, turn on IsMoving
        bool isMoving = moveInput.sqrMagnitude > 0.01f;
        anim.SetBool("IsMoving", isMoving);

        // Convert 2D input to 3D movement on X/Z only
        Vector3 moveDirection = new Vector3(moveInput.x, 0f, moveInput.y);

        // // Apply movement
        // transform.position += moveDirection * moveSpeed * Time.deltaTime;

        // Apply rotation only if moving
        if (isMoving)
        {
            // Rotate to face movement direction
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // Apply movement
            transform.position += moveDirection * moveSpeed * Time.deltaTime;
        }
    }

    void HandleShooting()
    {
        bool isShooting = ShootAction.action.IsPressed();
        anim.SetBool("IsShooting", isShooting);

        if (i < 1)
        {
            DefaultGunPos = gun.localPosition;
            i++;
        }

        if (isShooting && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;

            // Move gun
            gun.localPosition = DefaultGunPos + new Vector3(0f, 0f, 0.04f);
            gun.localRotation = Quaternion.Euler(2f, 0f, 0f);

            // ====== MOUSE TO WORLD ======
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            Vector3 mousePos = new Vector3(
                mouseScreenPos.x,
                mouseScreenPos.y,
                cam.transform.position.y - spawnpoint.transform.position.y
            );
            mousePos = cam.ScreenToWorldPoint(mousePos);

            Vector3 targetPos = new Vector3(mousePos.x, spawnpoint.transform.position.y, mousePos.z);

            // ====== SPAWN BULLET ======
            GameObject b = Instantiate(bulletPrefab, spawnpoint.transform.position, Quaternion.identity);
            b.GetComponent<BulletController>().SetDirection(targetPos);
            Destroy(b, 3f);
        }
        else if (!isShooting)
        {
            // reset gun
            gun.localPosition = DefaultGunPos;
            gun.localRotation = Quaternion.Euler(0f, 0f, 0f);
        }
    }
}
