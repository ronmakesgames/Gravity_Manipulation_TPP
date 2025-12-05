using UnityEngine;

public class CollectCubes : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CubePoints"))
        {        
            GameManager.Instance.AddCube();
       
            Destroy(other.gameObject);
        }
    }
}
