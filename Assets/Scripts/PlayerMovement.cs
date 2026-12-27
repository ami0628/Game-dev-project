using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class PlayerMovement : MonoBehaviour
{

    private CharacterController controller;
    public Transform playerCamera;
    private Animator anim;

    public float crouchHeight = 1.0f;
    public float crouchSpeed = 10f;

    private float standingHeight;
    private float standingCenterY;
    private float standingCameraY;

    public float speed = 30f;
    private float horizontalInput;
    private float forwardInput;

    public float jumpForce = 6.0f;
    public float gravity = -40f;
    private float groundedGravity = -2f;


    public float strafeForce = 100f;
    public float strafeDecay = 5.0f;
    private float strafeTimer = 0f;

    private Vector3 playerVelocity;

    private float mouseXInput;
    private float mouseYInput;
    private float cameraPitch = 0.0f;
    public float mouseSensitivity = 10f;


    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponentInChildren<Animator>();

        standingHeight = controller.height;
        standingCenterY = controller.center.y;
        standingCameraY = playerCamera.localPosition.y;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (InventoryManager.IsOpen) return;

        //get player input from adjustable key bindings
        horizontalInput = 0f;
        forwardInput = 0f;
        if (InventoryManager.Held("Move Right")) horizontalInput += 1f;
        if (InventoryManager.Held("Move Left")) horizontalInput -= 1f;
        if (InventoryManager.Held("Move Forward")) forwardInput += 1f;
        if (InventoryManager.Held("Move Back")) forwardInput -= 1f;

        mouseXInput = Input.GetAxis("Mouse X") * InventoryManager.Sensitivity;
        mouseYInput = Input.GetAxis("Mouse Y") * InventoryManager.Sensitivity;

        // movement vector (transform.right + transform.forward get unit vector relative to where player is facing)
        Vector3 move = (transform.right * horizontalInput + transform.forward * forwardInput);
        if (move.sqrMagnitude > 1f) move.Normalize();
        if (controller.isGrounded)
        {
            if (move.sqrMagnitude > 0.01f) { anim.SetInteger("AnimationPar", 1); }
            else { anim.SetInteger("AnimationPar", 0); }
        }
        else { anim.SetInteger("AnimationPar", 2); }


            // movement from WASD input + external (strafing etc...)
            Vector3 totalMovement = (move * speed) + playerVelocity;

        // mouse movement turns player / camera
        transform.Rotate(Vector3.up * mouseXInput * mouseSensitivity);
        cameraPitch -= (mouseYInput * mouseSensitivity);
        cameraPitch = Mathf.Clamp(cameraPitch, -90f, 90f);
        playerCamera.localEulerAngles = new Vector3(cameraPitch, 0f, 0f);


        //Jump
        if (controller.isGrounded && playerVelocity.y < 0) { playerVelocity.y = groundedGravity; }

        if (InventoryManager.Pressed("Jump") && controller.isGrounded)
        {
            playerVelocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }

        playerVelocity.y += (gravity * Time.deltaTime);


        //Strafe
        if (strafeTimer > 0f) { strafeTimer -= Time.deltaTime; }
        else
        {
            if (InventoryManager.Pressed("Strafe"))
            {
                bool moveLeft = InventoryManager.Held("Move Left");
                bool moveRight = InventoryManager.Held("Move Right");

                if (moveLeft)
                {
                    playerVelocity += (transform.right * strafeForce * -1);
                }

                if (moveRight)
                {
                    playerVelocity += (transform.right * strafeForce * 1);
                }

                if (!moveLeft && !moveRight)
                {
                    playerVelocity += (transform.forward * strafeForce * 1);
                }
                strafeTimer = 1f;
            }
        }

        // decay strafe momentume
        //lerp (linear interpolation) gets value between current velocity and 0, amplified by the time/ strafe decay
        playerVelocity.x = Mathf.Lerp(playerVelocity.x, 0, strafeDecay * Time.deltaTime);
        playerVelocity.z = Mathf.Lerp(playerVelocity.z, 0, strafeDecay * Time.deltaTime);

        //Crouch
        bool crouching = InventoryManager.Held("Crouch") || !canStand();
        float targetHeight = crouching ? crouchHeight : standingHeight;
        controller.height = Mathf.Lerp(controller.height, targetHeight, crouchSpeed * Time.deltaTime);

        float heightLost = standingHeight - controller.height;
        controller.center = new Vector3(controller.center.x, (standingCenterY - heightLost / 2f), controller.center.z);
        playerCamera.localPosition = new Vector3(playerCamera.localPosition.x, standingCameraY - heightLost, playerCamera.localPosition.z);






        controller.Move(totalMovement * Time.deltaTime);

    }

    bool canStand()
    {
        float bottomY = standingCenterY - standingHeight / 2f;


        // transform point converts local point into world position, and handles scale of player correctlys
        Vector3 origin = transform.TransformPoint(new Vector3(controller.center.x, bottomY + crouchHeight, controller.center.z));

        // distance of headroom needed, multiplied by scale of player
        float distance = (standingHeight - crouchHeight) * transform.lossyScale.y;

        return !Physics.Raycast(origin, Vector3.up, distance);
    }
}
