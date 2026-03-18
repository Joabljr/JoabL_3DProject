using UnityEngine;

public class FirstPersonController : MonoBehaviour
{
    private CharacterController characterController;
    public float speed = 5.0f;
    public float mouseSensitivity = 2.0f;
    public float UpDownRange = 60.0f;
    float verticalRotation;

    private Camera cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        cam = Camera.main;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

void Update()
    {
        Movement();
        MouseLook();
    }
    // Update is called once per frame
    void Movement()
    {
        float verInput = Input.GetAxis("Vertical");
        float horInput = Input.GetAxis("Horizontal");
        float verSpeed = verInput * speed;
        float horSpeed = horInput * speed;

        Vector3 horizontalMovement = new Vector3(horSpeed, 0, verSpeed);
        horizontalMovement = transform.rotation * horizontalMovement;
        characterController.Move(horizontalMovement * Time.deltaTime);
    }

    void MouseLook()
    {
        float mouseXrotation = Input.GetAxis("Mouse X") * mouseSensitivity;
        transform.Rotate(0, mouseXrotation, 0);
        verticalRotation -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        verticalRotation = Mathf.Clamp(verticalRotation, -UpDownRange, UpDownRange);
        cam.transform.localRotation = Quaternion.Euler(verticalRotation, 0, 0);
    }
    
}
