//Majority of the script courtesy of @Brogrammer1 on YouTube

using Mono.Cecil.Cil;
using System.Collections;

using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.InputSystem.Controls;



[RequireComponent(typeof(CharacterController))]

public class playerMovement : MonoBehaviour

{

    public Camera playerCamera;

    public Object player; //May be of use later? Could remove

    public float walkSpeed = 12f;

    public float slideBoostSpeed = 20f; //walkSpeed +8 (for some reason it won't allow me to put 'walkSpeed' inside the definition for 'slideBoostSpeed'

    public float jumpPower = 7f;

    public float gravity = 10f;

    public float lookSpeed = 2f;

    public float lookXLimit = 45f;

    public float defaultHeight = 2f;

    public float crouchHeight = 1f;

    private bool shouldDecay = false;

    public float momentumStartedLerping = 20f;
    public float momentumEndedLerping = 12f;

    public float startTime;
    public float endTime;

    private void startDecay() //Get this shit working, currently need to find a way to have this function trigger once in a single slide
    {
        startTime = Time.time;

        slideMomentumDecay(startTime, endTime);
    }

    private void slideMomentumDecay(float startTime, float endTime = 2) //Get this shit working too, not sure if its properly returning the result
    {
        float timeSinceStarted = Time.time - startTime;

       float percentageComplete = timeSinceStarted / endTime;

       float result = slideBoostSpeed - (8 * -percentageComplete);
    }


    private Vector3 moveDirection = Vector3.zero;

    private float rotationX = 0;

    private CharacterController characterController;



    private bool canMove = true;



    void Start()

    {

        characterController = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;

    }



    void Update()

    {

        Vector3 forward = transform.TransformDirection(Vector3.forward);

        Vector3 right = transform.TransformDirection(Vector3.right);


        float curSpeedX = canMove ? (walkSpeed) * Input.GetAxis("Vertical") : 0;

        float curSpeedY = canMove ? (walkSpeed) * Input.GetAxis("Horizontal") : 0;

        float movementDirectionY = moveDirection.y;

        moveDirection = (forward * curSpeedX) + (right * curSpeedY);


        if (Input.GetButton("Jump") && canMove && characterController.isGrounded)

        {

            moveDirection.y = jumpPower;

        }

        else

        {

            moveDirection.y = movementDirectionY;

        }



        if (!characterController.isGrounded)

        {

            moveDirection.y -= gravity * Time.deltaTime;

        }



        if (Input.GetKey(KeyCode.LeftControl) && canMove)

        {

            characterController.height = crouchHeight;

            if (characterController.isGrounded)
            {
                walkSpeed = slideBoostSpeed;
            }
        }
        else

        {

            characterController.height = defaultHeight;

            walkSpeed = 12f;

        }



            characterController.Move(moveDirection * Time.deltaTime);



            if (canMove)

            {

                rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;

                rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

                playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);

                transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);

            }

        }

}