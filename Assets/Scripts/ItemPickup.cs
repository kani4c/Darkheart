using Unity.VisualScripting;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public Transform parentTransform;
    public Transform itemStorage;
    public CapsuleCollider hitBox;
    public MeshRenderer render;
    private int playerLayer = 6;
    private bool isPickedUp = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == playerLayer || !isPickedUp)
        {
            render.enabled = false;
            parentTransform.parent = itemStorage;
            isPickedUp = true;
        }
    }

}
