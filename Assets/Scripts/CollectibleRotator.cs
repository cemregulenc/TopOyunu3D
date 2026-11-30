using UnityEngine;

public class CollectibleRotator : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(new Vector3(15f, 30f, 45f) * Time.deltaTime);
    }
}