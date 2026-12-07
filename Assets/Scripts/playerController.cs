using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class playerController : MonoBehaviour
{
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
    public Rigidbody rb;


    // Update is called once per frame
    async Task Update()
    {
        currentDashCooldown -= Time.deltaTime;

        if (Input.GetKeyDown(dashKey) && !isDashing && currentDashCooldown <= 0 && energyManager.currentEnergy > energyCost)
        {
            isDashing = true;
            await Awaitable.WaitForSecondsAsync(dashLength);
            isDashing = false;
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
        rb.MovePosition(rb.position + movement * Speed * Time.fixedDeltaTime);

        Vector3 lookDirection = mousePos - transform.position;
        lookDirection.y = 0f;
        Quaternion angle = Quaternion.LookRotation(lookDirection);
        rb.rotation = angle;
    }
}
