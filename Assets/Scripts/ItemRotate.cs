using UnityEngine;

public class ItemRotate : MonoBehaviour
{
    [Header("Intervals divisible by 360 pls")]
    [SerializeField] public Vector3 rotation;

    public void Update()
    {
        transform.Rotate(rotation * Time.deltaTime);
    }
}
