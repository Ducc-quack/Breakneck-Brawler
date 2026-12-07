using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class playerController : MonoBehaviour
{
    public Camera playerCamera;
    public float walkSpeed;
    public float dashSpeed;
    private Vector3 movement;
    private Vector3 mousePos;
    public Rigidbody rb;


    // Update is called once per frame
    void Update()
    {
        Vector3 scaledMouse = Input.mousePosition;
        scaledMouse.x = (Input.mousePosition.x / Screen.width) * playerCamera.targetTexture.width;
        scaledMouse.y = (Input.mousePosition.y / Screen.height) * playerCamera.targetTexture.height;

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.z = Input.GetAxisRaw("Vertical");
        movement.Normalize();
        Plane floor = new Plane (Vector3.up, transform.position);
        Ray cameraRay = playerCamera.ScreenPointToRay(scaledMouse);
        if (floor.Raycast(cameraRay, out float hitDistance))
        {
            mousePos = cameraRay.GetPoint(hitDistance);
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * walkSpeed * Time.fixedDeltaTime);

        Vector3 lookDirection = mousePos - transform.position;
        lookDirection.y = 0f;
        Quaternion angle = Quaternion.LookRotation(lookDirection);
        rb.rotation = angle;
    }
}
