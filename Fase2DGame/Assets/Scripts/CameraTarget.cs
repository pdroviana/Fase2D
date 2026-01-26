using UnityEngine;

public class CameraTarget : MonoBehaviour
{
    
    public GameObject target;
    
    void Start()
    {
        
    }

   
    void Update()
    {
        transform.position = new Vector3(target.transform.position.x, target.transform.position.y, transform.position.z);
    }
}
