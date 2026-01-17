using UnityEngine;

public class ObjectTransformer : MonoBehaviour
{
    public static Transform activeObject; 
    public float moveStep = 0.1f; // Déplacement
    public float rotateStep = 15f; // Rotation
    public float scaleStep = 0.05f;  // Taille (5% par clic)

    // couper la gravité 
    void DisablePhysics()
    {
        if (activeObject != null)
        {
            Rigidbody rb = activeObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true; 
            }
        }
    }

    // AXE X (Gauche / Droite) 
    public void MoveXPlus()
    {
        DisablePhysics(); 
        if (activeObject != null) activeObject.Translate(Vector3.right * moveStep, Space.World);
    }
    public void MoveXMinus()
    {
        DisablePhysics();
        if (activeObject != null) activeObject.Translate(Vector3.left * moveStep, Space.World);
    }

    // AXE Y (Haut / Bas)
    public void MoveYPlus()
    {
        DisablePhysics();
        if (activeObject != null) activeObject.Translate(Vector3.up * moveStep, Space.World);
    }
    public void MoveYMinus()
    {
        DisablePhysics();
        if (activeObject != null) activeObject.Translate(Vector3.down * moveStep, Space.World);
    }

    // AXE Z (Avant / Arrière) 
    public void MoveZPlus()
    {
        DisablePhysics();
        if (activeObject != null) activeObject.Translate(Vector3.forward * moveStep, Space.World);
    }
    public void MoveZMinus()
    {
        DisablePhysics();
        if (activeObject != null) activeObject.Translate(Vector3.back * moveStep, Space.World);
    }


    public void RotateYPlus()
    {
        DisablePhysics();
        if (activeObject != null) 
            activeObject.Rotate(0, rotateStep, 0, Space.World); // Tourne à droite
    }

    public void RotateYMinus()
    {
        DisablePhysics();
        if (activeObject != null) 
            activeObject.Rotate(0, -rotateStep, 0, Space.World); // Tourne à gauche
    }


    public void ScalePlus()
    {
        DisablePhysics();
        if (activeObject != null)
            activeObject.localScale += new Vector3(scaleStep, scaleStep, scaleStep); // On grossit tout
    }

    public void ScaleMinus()
    {
        DisablePhysics();
        if (activeObject != null)
        {
            if (activeObject.localScale.x > scaleStep)
                activeObject.localScale -= new Vector3(scaleStep, scaleStep, scaleStep);
        }
    }


    //Bonus

    public void SetColorRed()
    {
        if (activeObject != null)
        {
            MeshRenderer renderer = activeObject.GetComponent<MeshRenderer>();
            
            if (renderer != null)
            {
                renderer.material.color = Color.red;
            }
        }
    }

    public void SetColorBlue()
    {
        if (activeObject != null)
        {
            MeshRenderer renderer = activeObject.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.blue;
            }
        }
    }
    
    public void SetColorWhite()
    {
        if (activeObject != null)
        {
            MeshRenderer renderer = activeObject.GetComponent<MeshRenderer>();
            if (renderer != null) renderer.material.color = Color.white;
        }
    }


    // fonction de suppression

    public void DeleteActiveObject()
    {
        if (activeObject != null)
        {
            Destroy(activeObject.gameObject);
            
            activeObject = null; 
        }
    }
}