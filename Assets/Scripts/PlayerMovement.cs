using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] float movementSpeed = 5f;
    [SerializeField] float jumpForce = 5f;

    [SerializeField] Transform groundCheck;
    [SerializeField] LayerMask ground;
    private float CameraPitch;
    public float MaxLookAngle;
    public float XSensitivity;
    public float YSensitivity;
    public GameObject Cam;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float HorizontalMouseMovement = Input.GetAxisRaw("Mouse X") * XSensitivity;
        float VerticalMouseMovement = Input.GetAxisRaw("Mouse Y") * YSensitivity;

        // Turn the whole player left/right
        transform.Rotate(0f, HorizontalMouseMovement, 0f, Space.Self);

        //Track pitch ourselves and never read it back from the transform
        CameraPitch -= VerticalMouseMovement;
        CameraPitch = Mathf.Clamp(CameraPitch, -MaxLookAngle, MaxLookAngle);

        // Y and Z are always 0, so the camera can never roll upside down
        Cam.transform.localEulerAngles = new Vector3(CameraPitch, 0f, 0f);

        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        rb.velocity = new Vector3(horizontalInput * movementSpeed, rb.velocity.y, verticalInput * movementSpeed);

        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            rb.velocity = new Vector3(rb.velocity.x, jumpForce, rb.velocity.z);
        }
    }

    bool IsGrounded()
    {
        return Physics.CheckSphere(groundCheck.position, .1f, ground);
    }
}
