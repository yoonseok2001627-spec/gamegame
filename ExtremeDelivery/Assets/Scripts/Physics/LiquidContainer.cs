using UnityEngine;

namespace Antigravity.Physics
{
    public class LiquidContainer : MonoBehaviour
    {
        [Header("Liquid Settings")]
        public float fillAmount = 0.8f; // 0 to 1
        public float viscosity = 0.1f;
        public float sloshSpeed = 5f;
        public float spillThresholdAngle = 60f;

        [Header("Visuals")]
        public Transform liquidSurface; // The visual plane of the liquid
        public ParticleSystem spillParticles;

        private float currentSlosh = 0f;
        private float sloshVelocity = 0f;
        private float containerAngle = 0f;

        void Update()
        {
            SimulateSlosh();
            CheckSpill();
            UpdateVisuals();
        }

        void SimulateSlosh()
        {
            // Get container rotation
            float targetAngle = transform.eulerAngles.z;
            if (targetAngle > 180) targetAngle -= 360;
            
            // Calculate angular velocity (simplified)
            float deltaAngle = targetAngle - containerAngle;
            containerAngle = targetAngle;

            // Spring-Mass system for the liquid surface
            // The liquid wants to stay horizontal (world up), so it opposes the container angle
            float targetSlosh = -containerAngle; 
            
            // Add momentum from rotation
            sloshVelocity += (deltaAngle * sloshSpeed) - (currentSlosh - targetSlosh) * sloshSpeed * Time.deltaTime;
            
            // Damping
            sloshVelocity *= (1f - viscosity);
            
            currentSlosh += sloshVelocity * Time.deltaTime;
            
            // Clamp slosh to container limits
            currentSlosh = Mathf.Clamp(currentSlosh, -80f, 80f);
        }

        void CheckSpill()
        {
            // If the relative angle of the liquid surface to the container rim is too high
            float relativeAngle = Mathf.Abs(currentSlosh - containerAngle); // Rough approximation
            
            // Actually, we just care if the liquid surface angle in world space is too steep relative to the container's up vector?
            // Simplified: If the container is tilted > threshold, spill.
            
            if (Mathf.Abs(containerAngle) > spillThresholdAngle)
            {
                Spill();
            }
        }

        void Spill()
        {
            if (fillAmount > 0)
            {
                fillAmount -= Time.deltaTime * 0.5f; // Drain
                if (spillParticles != null && !spillParticles.isPlaying)
                {
                    spillParticles.Play();
                }
                
                // Notify Game Manager of "Spill" event (fail condition or score penalty)
                // Antigravity.Game.GameManager.Instance.OnSpill();
            }
            else
            {
                if (spillParticles != null && spillParticles.isPlaying) spillParticles.Stop();
            }
        }

        void UpdateVisuals()
        {
            if (liquidSurface != null)
            {
                // Rotate the surface to match the simulation
                // We want the surface to rotate relative to the container
                liquidSurface.localRotation = Quaternion.Euler(0, 0, currentSlosh);
                
                // Scale Y based on fill amount
                Vector3 scale = liquidSurface.localScale;
                scale.y = fillAmount;
                liquidSurface.localScale = scale;
            }
        }
    }
}
