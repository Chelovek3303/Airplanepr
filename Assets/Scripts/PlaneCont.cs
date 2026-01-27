using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaneCont : MonoBehaviour
{
    [Header("Speed Settings")]
    [SerializeField] private float minSpeed = 20f;
    [SerializeField] private float maxSpeed = 100f;
    [SerializeField] private float acceleration = 5f;
    [SerializeField] private float deceleration = 8f;
    private float currentSpeed;

    [Header("Rotation Settings")]
    [SerializeField] private float pitchSpeed = 30f;
    [SerializeField] private float rollSpeed = 60f;
    [SerializeField] private float yawSpeed = 15f;

    [Header("Camera Settings")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float cameraFollowDistance = 10f;
    [SerializeField] private float cameraHeight = 3f;
    [SerializeField] private float cameraSmoothness = 5f;

    
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentSpeed = minSpeed;

        if (cameraTransform == null)
        {
            Debug.LogError("Camera Transform not assigned!");
        }

       
    }

    private void Update()
    {
        HandleInput();
        
    }

    private void FixedUpdate()
    {
        MovePlane();
        UpdateCameraPosition();
    }

    private void HandleInput()
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed = Mathf.Lerp(currentSpeed, maxSpeed, acceleration * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.LeftControl))
        {
            currentSpeed = Mathf.Lerp(currentSpeed, minSpeed, deceleration * Time.deltaTime);
        }

        currentSpeed = Mathf.Clamp(currentSpeed, minSpeed, maxSpeed);
    }

    private void MovePlane()
    {
        rb.velocity = transform.forward * currentSpeed;

        float pitch = Input.GetAxis("Vertical") * pitchSpeed * Time.fixedDeltaTime;
        float roll = Input.GetAxis("Horizontal") * rollSpeed * Time.fixedDeltaTime;
        float yaw = 0f;

        if (Input.GetKey(KeyCode.Q)) yaw = -yawSpeed * Time.fixedDeltaTime;
        if (Input.GetKey(KeyCode.E)) yaw = yawSpeed * Time.fixedDeltaTime;

        Quaternion rotation = Quaternion.Euler(pitch, yaw, -roll);
        rb.MoveRotation(rb.rotation * rotation);
    }

    private void UpdateCameraPosition()
    {
        if (cameraTransform == null) return;

        Vector3 targetPosition = transform.position - transform.forward * cameraFollowDistance + Vector3.up * cameraHeight;
        cameraTransform.position = Vector3.Lerp(cameraTransform.position, targetPosition, cameraSmoothness * Time.deltaTime);
        cameraTransform.LookAt(transform);
    }

   
}
