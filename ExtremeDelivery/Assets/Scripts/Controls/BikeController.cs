using UnityEngine;

namespace Antigravity.Controls
{
    public class BikeController : MonoBehaviour
    {
        [Header("Bike Settings")]
        public float accelerationForce = 15f;
        public float brakeForce = 5f;
        public float tiltSensitivity = 3f;
        public float maxTiltAngle = 60f;
        public float gyroSmoothing = 0.1f;

        [Header("References")]
        public Rigidbody2D rb;
        public WheelJoint2D backWheel;
        public WheelJoint2D frontWheel;
        public ParticleSystem exhaustParticles;

        private float currentTilt = 0f;
        private float targetTilt = 0f;
        private bool isAccelerating = false;
        private bool isFeverMode = false;

        // Fever Multipliers
        private float speedMultiplier = 1f;
        private float stabilityMultiplier = 1f;

        void Start()
        {
            if (SystemInfo.supportsGyroscope)
            {
                Input.gyro.enabled = true;
            }
        }

        void Update()
        {
            HandleInput();
            UpdateVisuals();
        }

        void FixedUpdate()
        {
            ApplyPhysics();
        }

        void HandleInput()
        {
            // Touch / Mouse Input
            isAccelerating = Input.GetMouseButton(0) || (Input.touchCount > 0);

            // Gyro Input
            float rawTilt = 0f;
            #if UNITY_EDITOR
            rawTilt = -Input.GetAxis("Horizontal");
            #else
            if (SystemInfo.supportsGyroscope)
            {
                // Remap gravity.x (-1 to 1) to tilt
                rawTilt = Input.gyro.gravity.x * tiltSensitivity;
            }
            else
            {
                rawTilt = Input.acceleration.x * tiltSensitivity;
            }
            #endif

            // Smooth the tilt
            targetTilt = Mathf.Clamp(rawTilt, -1f, 1f);
            currentTilt = Mathf.Lerp(currentTilt, targetTilt, 1f - gyroSmoothing);
        }

        void ApplyPhysics()
        {
            JointMotor2D motor = backWheel.motor;
            
            if (isAccelerating)
            {
                motor.motorSpeed = -1000f * speedMultiplier;
                motor.maxMotorTorque = accelerationForce * speedMultiplier;
            }
            else
            {
                // Braking / Coasting
                motor.motorSpeed = 0;
                motor.maxMotorTorque = brakeForce; 
            }
            
            backWheel.motor = motor;
            backWheel.useMotor = isAccelerating || motor.maxMotorTorque > 0;

            // Tilt Control (Torque)
            float torque = currentTilt * 80f * stabilityMultiplier;
            rb.AddTorque(torque);

            // Stability Assist (Upright Force)
            // In Fever mode, we help the player stay upright
            if (isFeverMode)
            {
                float angle = transform.eulerAngles.z;
                if (angle > 180) angle -= 360;
                rb.AddTorque(-angle * 2f); // Self-balancing
            }
        }

        void UpdateVisuals()
        {
            if (isAccelerating && exhaustParticles != null && !exhaustParticles.isPlaying)
            {
                exhaustParticles.Play();
            }
            else if (!isAccelerating && exhaustParticles != null && exhaustParticles.isPlaying)
            {
                exhaustParticles.Stop();
            }
        }

        public void SetFeverMode(bool active)
        {
            isFeverMode = active;
            speedMultiplier = active ? 1.5f : 1f;
            stabilityMultiplier = active ? 1.5f : 1f;
        }
    }
}
