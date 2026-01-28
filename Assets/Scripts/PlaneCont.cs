using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlaneCont : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI pitchText, altitudeText;
    [SerializeField] private TextMeshProUGUI yawText;
    [SerializeField] private TextMeshProUGUI rollText; 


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
        if (speedText != null)
            speedText.text = $"<b>SPD:</b> {currentSpeed:F1} m/s ({currentSpeed * 3.6f:F1} km/h)";
        Vector3 euler = transform.eulerAngles;
        if (pitchText != null) pitchText.text = $"<b>PITCH:</b> {euler.x:F1}°";
        if (altitudeText != null) altitudeText.text = $"<b>ALT:</b> {transform.position.y:F0}m";
        if (yawText != null) yawText.text = $"<b>YAW:</b> {euler.y:F1}°";
        if (rollText != null) rollText.text = $"<b>ROLL:</b> {euler.z:F1}°";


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
