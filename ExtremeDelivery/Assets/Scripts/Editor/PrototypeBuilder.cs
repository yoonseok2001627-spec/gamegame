#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Antigravity.Physics;
using Antigravity.Controls;
using Antigravity.Game;
using Antigravity.Environment;

namespace Antigravity.EditorTools
{
    public class PrototypeBuilder : EditorWindow
    {
        [MenuItem("Antigravity/Build Prototype Scene")]
        public static void BuildScene()
        {
            // 1. Setup Scene
            GameObject camera = GameObject.FindMainCamera();
            if (camera == null)
            {
                camera = new GameObject("Main Camera");
                camera.AddComponent<Camera>();
                camera.tag = "MainCamera";
            }
            camera.transform.position = new Vector3(0, 0, -10);

            // 2. Create Game Manager
            GameObject gmObj = new GameObject("GameManager");
            GameManager gm = gmObj.AddComponent<GameManager>();

            // 3. Create Player (Bike)
            GameObject bikeObj = new GameObject("Bike");
            bikeObj.tag = "Player";
            bikeObj.transform.position = new Vector3(0, 0, 0);
            
            // Bike Body
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Body";
            body.transform.parent = bikeObj.transform;
            body.transform.localScale = new Vector3(2, 0.5f, 1);
            
            Rigidbody2D rb = bikeObj.AddComponent<Rigidbody2D>();
            rb.mass = 10f;
            
            BikeController controller = bikeObj.AddComponent<BikeController>();
            controller.rb = rb;
            
            // Wheels
            GameObject wheel1 = CreateWheel(new Vector3(-1, -0.5f, 0), bikeObj.transform);
            GameObject wheel2 = CreateWheel(new Vector3(1, -0.5f, 0), bikeObj.transform);
            
            WheelJoint2D wj1 = bikeObj.AddComponent<WheelJoint2D>();
            wj1.connectedBody = wheel1.GetComponent<Rigidbody2D>();
            wj1.anchor = new Vector3(-1, -0.5f, 0);
            
            WheelJoint2D wj2 = bikeObj.AddComponent<WheelJoint2D>();
            wj2.connectedBody = wheel2.GetComponent<Rigidbody2D>();
            wj2.anchor = new Vector3(1, -0.5f, 0);
            
            controller.backWheel = wj1;
            controller.frontWheel = wj2;
            
            gm.player = controller;

            // 4. Create Delivery Item (Soft Body)
            GameObject jelly = new GameObject("DeliveryItem_Jelly");
            jelly.transform.position = new Vector3(0, 1.5f, 0);
            jelly.transform.parent = bikeObj.transform; // Attach to bike
            
            SoftBody sb = jelly.AddComponent<SoftBody>();
            sb.InitializeSoftBody(); // Will create mesh
            
            // Create Material for Jelly
            Material jellyMat = new Material(Shader.Find("Standard"));
            jellyMat.color = new Color(1f, 0.5f, 0.5f, 0.8f); // Pink Jelly
            sb.material = jellyMat;

            // 5. Create Environment
            GameObject envObj = new GameObject("Environment");
            StageGenerator stageGen = envObj.AddComponent<StageGenerator>();
            
            // Create Ground Prefab
            GameObject groundPrefab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            groundPrefab.name = "GroundChunk";
            BoxCollider2D bc = groundPrefab.AddComponent<BoxCollider2D>();
            groundPrefab.SetActive(false); 
            stageGen.groundPrefab = groundPrefab;

            // Create Obstacle Prefabs
            GameObject bumpPrefab = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bumpPrefab.name = "Obstacle_Bump";
            bumpPrefab.transform.localScale = new Vector3(1, 0.5f, 1);
            bumpPrefab.AddComponent<CircleCollider2D>();
            bumpPrefab.SetActive(false);

            GameObject potholePrefab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            potholePrefab.name = "Obstacle_Pothole";
            potholePrefab.transform.localScale = new Vector3(1.5f, 0.1f, 1);
            potholePrefab.AddComponent<BoxCollider2D>();
            potholePrefab.SetActive(false);

            stageGen.obstaclePrefabs = new GameObject[] { bumpPrefab, potholePrefab };
            
            // 6. Fever Effect
            GameObject feverObj = new GameObject("FeverEffect");
            feverObj.transform.parent = camera.transform;
            feverObj.transform.localPosition = new Vector3(0, 0, 1);
            // Simple visual placeholder (e.g., a colored quad)
            GameObject feverQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            feverQuad.transform.parent = feverObj.transform;
            feverQuad.transform.localPosition = Vector3.zero;
            feverQuad.transform.localScale = new Vector3(10, 10, 1);
            Material feverMat = new Material(Shader.Find("Sprites/Default"));
            feverMat.color = new Color(1, 0.8f, 0, 0.2f); // Gold tint
            feverQuad.GetComponent<MeshRenderer>().material = feverMat;
            feverObj.SetActive(false);
            
            gm.feverEffect = feverObj;

            // 7. Camera Follow
            CameraFollow follow = camera.AddComponent<CameraFollow>();
            follow.target = bikeObj.transform;

            Debug.Log("Prototype Scene Built Successfully!");
        }

        static GameObject CreateWheel(Vector3 pos, Transform parent)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            wheel.transform.position = parent.position + pos;
            wheel.transform.localScale = Vector3.one * 0.8f;
            Rigidbody2D rb = wheel.AddComponent<Rigidbody2D>();
            rb.mass = 2f;
            CircleCollider2D cc = wheel.AddComponent<CircleCollider2D>();
            return wheel;
        }
    }

    // Simple Camera Follow Script
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0, 2, -10);
        
        void LateUpdate()
        {
            if(target) transform.position = Vector3.Lerp(transform.position, target.position + offset, Time.deltaTime * 5f);
        }
    }
}
#endif
