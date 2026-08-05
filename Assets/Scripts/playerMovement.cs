//Majority of the script courtesy of @Brogrammer1 on YouTube

using Mono.Cecil.Cil;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UIElements;



[RequireComponent(typeof(CharacterController))]

public class playerMovement : MonoBehaviour

{
    //General movement variables
    public Camera playerCamera;

    public float walkSpeed = 12f;

    public float staticWalkSpeed = 12f;
    public float slideBoostSpeed = 25f;
    public float jumpPower = 7f;
    public float gravity = 10f;
    public float lookSpeed = 2f;
    public float lookXLimit = 45f;
    public float defaultHeight = 2f;
    public float crouchHeight = 1f;

    //Sliding
    private float startTime;
    private float endTime = 1f;
    private float lerpInterval = 0; //Not sure if this needs to be public
    private float timeSinceStarted;
    private float percentageComplete;
    private bool isBoosted = false;
    private bool isMovingNegativeOnYAxis = false;
    private float yAxisCheck;

    public float yAxisFloorForGravityBoostToSliding;
    public float timeDodgingFor = 0.5f;

    //Dodging
    private float dodgeStartTime;
    private float timeSpentDodging = 0;
    private bool isDodging = false;

    public float dodgeSpeed = 50;

    public bool isInvincible;

    public float maxDodgeCharges = 3; //Keeping as public variable for later when I rework chargesUi.cs
    public float dodgeCharges;

    private float timeSinceLastDodge = 0;
    private float dodgeCooldownStartTime = 0;

    public float dodgeCooldown = 3;

    private bool dodgesCharging;
    private bool maintainSpeed = false;
    private bool groundedAtStartOfFrame;

    //Double jump
    private float amountOfJumps = 0;
    public float staticAmountOfJumps = 2;

    //Other important variables
    private Vector3 moveDirection = Vector3.zero;

    private float rotationX = 0;

    private CharacterController characterController;

    private Transform playerTransform;

    public bool canMove = true;

    void Start()

    {

        dodgeCharges = maxDodgeCharges;

        characterController = GetComponent<CharacterController>();

        playerTransform = GetComponent<Transform>();

        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
    }

    private void dodgeCharging()
    {
        timeSinceLastDodge = Time.time - dodgeCooldownStartTime;
        if (timeSinceLastDodge > dodgeCooldown)
        {
            dodgeCharges += 1;
            timeSinceLastDodge = 0;
            dodgeCooldownStartTime = 0;
            if (dodgeCharges == maxDodgeCharges)
            {
                dodgesCharging = false;
            }
        }
    }
        void Update()

        {

            groundedAtStartOfFrame = characterController.isGrounded;

            if (characterController.isGrounded)
            {
                amountOfJumps = 0;
            }

            if (yAxisCheck > characterController.transform.position.y)
            {
                if (yAxisCheck > yAxisFloorForGravityBoostToSliding)
                {
                    if (Input.GetKey(KeyCode.LeftControl) && canMove && characterController.isGrounded)
                    {
                        walkSpeed = slideBoostSpeed;
                        isMovingNegativeOnYAxis = true;
                    }
                }
            }
            else
            {
                isMovingNegativeOnYAxis = false;
            }

            yAxisCheck = playerTransform.transform.position.y;


            if (Input.GetKeyDown(KeyCode.LeftControl))
            {
                if (characterController.isGrounded)
                {
                    startTime = Time.time;
                    isBoosted = true;
                }
            }

            if (isBoosted == true && isMovingNegativeOnYAxis == false && isDodging == false)
            {
                timeSinceStarted = Time.time - startTime;

                percentageComplete = Mathf.Lerp(timeSinceStarted, endTime, lerpInterval);

                walkSpeed = slideBoostSpeed + ((slideBoostSpeed - staticWalkSpeed) * -percentageComplete);
                if (timeSinceStarted >= endTime)
                {
                    isBoosted = false;
                }
            }

            Vector3 forward = transform.TransformDirection(Vector3.forward);

            Vector3 right = transform.TransformDirection(Vector3.right);


            float curSpeedX = canMove ? (walkSpeed) * Input.GetAxis("Vertical") : 0;

            float curSpeedY = canMove ? (walkSpeed) * Input.GetAxis("Horizontal") : 0;

            float movementDirectionY = moveDirection.y;

            moveDirection = (forward * curSpeedX) + (right * curSpeedY);


            if (Input.GetKeyDown(KeyCode.Space) && canMove && amountOfJumps < staticAmountOfJumps)
            {

                moveDirection.y = jumpPower;
                amountOfJumps++;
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

            }
            else
            {

                characterController.height = defaultHeight;

                walkSpeed = staticWalkSpeed;

            }

            characterController.Move(moveDirection * Time.deltaTime);


            if (dodgeCharges < maxDodgeCharges && dodgesCharging == false)
            {
                dodgesCharging = true;
            }
            else
            {
                if (dodgeCooldownStartTime == 0 && dodgesCharging == true)
                {
                    dodgeCooldownStartTime = Time.time;
                }
                else
                {
                    if (dodgesCharging == true)
                    {
                        dodgeCharging();
                    }

                }
            }

            if (Input.GetKeyDown(KeyCode.LeftShift) && dodgeCharges > 0 && isDodging == false)
            {
                walkSpeed = dodgeSpeed;
                dodgeCharges -= 1;
                dodgeStartTime = Time.time;
                isDodging = true;
                isInvincible = true;
                maintainSpeed = true;
            }
            else
            {
                if (timeSpentDodging < timeDodgingFor && isDodging)
                {
                    walkSpeed = dodgeSpeed;
                    timeSpentDodging = Time.time - dodgeStartTime;

                    if (Input.GetKey(KeyCode.Space) && isDodging && groundedAtStartOfFrame)
                    {
                        maintainSpeed = true;
                    }
                }
                else
                {
                    if (characterController.isGrounded)
                    {
                        maintainSpeed = false;
                    }
                    if (maintainSpeed == true)
                    {
                        isInvincible = false;
                        walkSpeed = dodgeSpeed;
                    }
                    if (timeSpentDodging >= timeDodgingFor && isDodging && maintainSpeed == false)
                    {
                        walkSpeed = staticWalkSpeed;
                        timeSpentDodging = 0;
                        isDodging = false;
                        isInvincible = false;
                    }
                }
            }


            if (canMove)
            {

                rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;

                rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

                playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);

                transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);

            }

        }

    }