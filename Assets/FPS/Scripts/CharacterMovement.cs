using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CharacterMovement : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 9f;
    public float crouchSpeed = 2.5f;
    public float jumpHeight = 1.2f;
    public float gravity = -18f;
    public float mouseSensitivity = 2f;
    public Transform cameraTransform;

    public float standHeight = 2f;
    public float crouchHeight = 1.5f;
    public float crouchCameraYOffset = -0.2f;
    public float crouchTransitionSpeed = 10f;

    private CharacterController controller;
    private float xRotation = 0f;
    private Vector3 velocity;
    private bool isGrounded;
    private bool isCrouching = false;

    private float currentHeight;
    private Vector3 cameraDefaultLocalPos;
    private Vector3 targetCameraPos;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;

        if (cameraTransform != null)
        {
            cameraDefaultLocalPos = cameraTransform.localPosition;
            targetCameraPos = cameraDefaultLocalPos;
        }
        currentHeight = standHeight;
        controller.height = standHeight;
    }

    void Update()
    {
        // Mouse ile kamera
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        transform.Rotate(Vector3.up * mouseX);

        // Yere basıyor mu?
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        // Eğilme kontrolü
        if (Input.GetKeyDown(KeyCode.LeftControl))
            isCrouching = true;
        else if (Input.GetKeyUp(KeyCode.LeftControl))
            isCrouching = false;

        // Hedef değerleri ayarla
        float targetHeight = isCrouching ? crouchHeight : standHeight;
        controller.height = Mathf.Lerp(controller.height, targetHeight, Time.deltaTime * crouchTransitionSpeed);

        targetCameraPos = cameraDefaultLocalPos + Vector3.up * (isCrouching ? crouchCameraYOffset : 0f);
        cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, targetCameraPos, Time.deltaTime * crouchTransitionSpeed);

        // Koşma, yürüme ve eğilme hızları
        float currentSpeed = walkSpeed;
        if (isCrouching)
            currentSpeed = crouchSpeed;
        else if (Input.GetKey(KeyCode.LeftShift))
            currentSpeed = runSpeed;

        // Hareket
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * currentSpeed * Time.deltaTime);

        // Zıplama
        if (Input.GetButtonDown("Jump") && isGrounded && !isCrouching)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        // Yerçekimi
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
