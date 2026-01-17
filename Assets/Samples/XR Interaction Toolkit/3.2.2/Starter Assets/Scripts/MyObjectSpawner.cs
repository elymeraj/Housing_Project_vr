using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit; 
using UnityEngine.XR.Interaction.Toolkit.Interactables; 

public class MyObjectSpawner : MonoBehaviour
{
    public GameObject meublePrefab;

    public void SpawnCube()
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        
        Transform cameraTransform = Camera.main.transform;
        cube.transform.position = cameraTransform.position + cameraTransform.forward * 1.0f; 
        cube.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);

        cube.AddComponent<XRGrabInteractable>();
        
        if (cube.GetComponent<Rigidbody>() == null)
            cube.AddComponent<Rigidbody>();
        
        ObjectTransformer.activeObject = cube.transform;
    }

    public void SpawnSphere()
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        
        Transform cameraTransform = Camera.main.transform;
        sphere.transform.position = cameraTransform.position + cameraTransform.forward * 1.0f;
        sphere.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);

        sphere.AddComponent<XRGrabInteractable>();
        
        if (sphere.GetComponent<Rigidbody>() == null)
            sphere.AddComponent<Rigidbody>();

        ObjectTransformer.activeObject = sphere.transform;
    }

    public void SpawnMeuble()
    {
        if (meublePrefab != null)
        {
            Transform cameraTransform = Camera.main.transform;
            
            GameObject newObj = Instantiate(meublePrefab, cameraTransform.position + cameraTransform.forward * 1.0f, Quaternion.identity);
            
            ObjectTransformer.activeObject = newObj.transform;
        }
        else
        {
            Debug.LogError("Attention : Tu as oublié de glisser le Prefab Sofa dans la case !");
        }
    }
}