using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Day/Night Settings")]
    [Tooltip("Duration of a full day in seconds")]
    public float dayDurationInSeconds = 120f;

    [Header("Optional Settings")]
    [Tooltip("Starting time of day (0-1, where 0=midnight, 0.5=noon)")]
    [Range(0f, 1f)]
    public float startTimeOfDay = 0.25f;

    [Tooltip("Enable to pause the day/night cycle")]
    public bool pauseCycle = false;

    private float currentTimeOfDay;
    private float rotationSpeed;

    void Start()
    {
        // Initialize the time of day
        currentTimeOfDay = startTimeOfDay;

        // Calculate rotation speed (360 degrees per day duration)
        CalculateRotationSpeed();

        // Set initial rotation
        UpdateLightRotation();
    }

    void Update()
    {
        if (!pauseCycle)
        {
            // Recalculate rotation speed in case dayDurationInSeconds changed in Inspector
            CalculateRotationSpeed();

            // Update time of day
            currentTimeOfDay += (Time.deltaTime / dayDurationInSeconds);

            // Keep time of day in 0-1 range
            if (currentTimeOfDay >= 1f)
            {
                currentTimeOfDay = 0f;
            }

            // Update the light rotation
            UpdateLightRotation();
        }
    }

    private void CalculateRotationSpeed()
    {
        // 360 degrees divided by day duration gives degrees per second
        rotationSpeed = 360f / dayDurationInSeconds;
    }

    private void UpdateLightRotation()
    {
        // Convert time of day (0-1) to rotation angle (0-360)
        float rotationAngle = currentTimeOfDay * 360f;

        // Rotate around the X-axis to simulate sun movement across the sky
        // You can adjust the axis based on your scene orientation
        transform.rotation = Quaternion.Euler(rotationAngle - 90f, 170f, 0f);
    }

    // Optional: Method to set time of day programmatically
    public void SetTimeOfDay(float time)
    {
        currentTimeOfDay = Mathf.Clamp01(time);
        UpdateLightRotation();
    }

    // Optional: Get current time of day
    public float GetTimeOfDay()
    {
        return currentTimeOfDay;
    }
}