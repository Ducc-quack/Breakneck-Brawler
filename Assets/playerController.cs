using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class playerController : MonoBehaviour
{
    public Camera playerCamera;
    public float walkSpeed;
    public float dashSpeed;

    private Vector3 velocity;
    private CharacterController characterController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 move  = (transform.right * moveX + transform.forward * moveZ).normalized;
        characterController.Move(move * walkSpeed * Time.deltaTime);
    }
}
