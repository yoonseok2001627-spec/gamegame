using UnityEngine;
using System.Collections.Generic;

namespace Antigravity.Physics
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class SoftBody : MonoBehaviour
    {
        [Header("Soft Body Settings")]
        public int columns = 5;
        public int rows = 5;
        public float width = 2f;
        public float height = 2f;
        public float stiffness = 150f;
        public float damping = 0.95f;
        public float mass = 0.5f;
        [Range(0f, 1f)] public float volumePreservation = 0.8f;

        [Header("Visuals")]
        public Material material;

        private Mesh mesh;
        private Vector3[] vertices;
        private PointMass[] points;
        private List<Spring> springs;
        private float targetArea;

        public class PointMass
        {
            public Vector2 position;
            public Vector2 prevPosition;
            public Vector2 velocity; // Calculated for damping
            public float mass;
        }

        public class Spring
        {
            public int pointA;
            public int pointB;
            public float restLength;
            public float stiffness;
        }

        void Start()
        {
            InitializeSoftBody();
        }

        public void InitializeSoftBody()
        {
            mesh = new Mesh();
            GetComponent<MeshFilter>().mesh = mesh;
            if(material != null) GetComponent<MeshRenderer>().material = material;

            points = new PointMass[columns * rows];
            springs = new List<Spring>();
            vertices = new Vector3[columns * rows];

            float dx = width / (columns - 1);
            float dy = height / (rows - 1);

            // Initialize Points
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    int idx = y * columns + x;
                    Vector2 pos = new Vector2(transform.position.x + x * dx - width/2, transform.position.y + y * dy - height/2);
                    points[idx] = new PointMass
                    {
                        position = pos,
                        prevPosition = pos,
                        mass = mass
                    };
                }
            }

            // Initialize Springs
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    int idx = y * columns + x;

                    // Structural
                    if (x < columns - 1) AddSpring(idx, idx + 1);
                    if (y < rows - 1) AddSpring(idx, idx + columns);
                    
                    // Shear (Cross)
                    if (x < columns - 1 && y < rows - 1)
                    {
                        AddSpring(idx, idx + columns + 1);
                        AddSpring(idx + 1, idx + columns);
                    }
                    
                    // Bending (Skip one) - Adds rigidity
                    if (x < columns - 2) AddSpring(idx, idx + 2);
                    if (y < rows - 2) AddSpring(idx, idx + columns * 2);
                }
            }
            
            targetArea = width * height; // Approximate target area
            UpdateMesh();
        }

        void AddSpring(int a, int b)
        {
            float dist = Vector2.Distance(points[a].position, points[b].position);
            springs.Add(new Spring { pointA = a, pointB = b, restLength = dist, stiffness = stiffness });
        }

        void FixedUpdate()
        {
            SimulateVerlet(Time.fixedDeltaTime);
            ResolveConstraints();
            ApplyVolumePreservation();
            CheckCollisions();
            UpdateMesh();
        }

        void SimulateVerlet(float dt)
        {
            Vector2 gravity = Physics2D.gravity;

            foreach (var p in points)
            {
                Vector2 velocity = p.position - p.prevPosition;
                p.prevPosition = p.position;
                
                // Damping
                velocity *= damping;

                // Verlet integration
                p.position += velocity + (gravity * dt * dt);
            }
        }

        void ResolveConstraints()
        {
            // Spring Constraints
            foreach (var s in springs)
            {
                var p1 = points[s.pointA];
                var p2 = points[s.pointB];

                Vector2 delta = p2.position - p1.position;
                float currentDist = delta.magnitude;
                if (currentDist == 0) continue;

                float difference = (currentDist - s.restLength) / currentDist;
                Vector2 correction = delta * 0.5f * s.stiffness * 0.01f * difference; // Tuned stiffness factor

                p1.position += correction;
                p2.position -= correction;
            }
        }

        void ApplyVolumePreservation()
        {
            if (volumePreservation <= 0) return;

            // Calculate current area (Shoelace formula for boundary points would be better, but we approximate)
            // For a grid, we can just try to expand/contract based on average distance from center
            
            Vector2 center = Vector2.zero;
            foreach (var p in points) center += p.position;
            center /= points.Length;

            // Simple expansion force from center
            foreach(var p in points)
            {
                Vector2 dir = p.position - center;
                p.position += dir * volumePreservation * 0.001f; 
            }
        }

        void CheckCollisions()
        {
            // Simple Ground Collision (y = -3 for prototype)
            // In real implementation, use Physics2D.CircleCast
            float groundY = -3.0f;
            
            foreach(var p in points)
            {
                if(p.position.y < groundY)
                {
                    p.position.y = groundY;
                    // Friction
                    float friction = 0.5f;
                    Vector2 vel = p.position - p.prevPosition;
                    p.prevPosition.x += vel.x * friction;
                }
            }
        }

        void UpdateMesh()
        {
            for (int i = 0; i < points.Length; i++)
            {
                vertices[i] = transform.InverseTransformPoint(points[i].position);
            }

            mesh.vertices = vertices;

            if (mesh.triangles.Length == 0)
            {
                int[] tris = new int[(columns - 1) * (rows - 1) * 6];
                int t = 0;
                for (int y = 0; y < rows - 1; y++)
                {
                    for (int x = 0; x < columns - 1; x++)
                    {
                        int i = y * columns + x;
                        tris[t++] = i;
                        tris[t++] = i + columns;
                        tris[t++] = i + 1;

                        tris[t++] = i + 1;
                        tris[t++] = i + columns;
                        tris[t++] = i + columns + 1;
                    }
                }
                mesh.triangles = tris;
                mesh.RecalculateNormals();
            }
            mesh.RecalculateBounds();
        }
    }
}
