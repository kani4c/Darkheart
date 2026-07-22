using Unity.VisualScripting;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public Transform parentTransform;
    public Transform itemStorage;
    public CapsuleCollider hitBox;
    public MeshRenderer render;
    public ItemEffects itemEffectsScript;
    public AddRemoveItems addRemoveItems;
    public Rigidbody itemRigidbody;
    private int playerLayer = 6;
    private bool isPickedUp = false;

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision);
        if (collision.gameObject.layer == playerLayer || !isPickedUp)
        {
            ItemTemplate UI = parentTransform.GetComponent<ItemTemplate>();
            render.enabled = false;
            itemEffectsScript.moveBetweenItemStorages(parentTransform, true);
            isPickedUp = true;
            addRemoveItems.addOrRemoveItem(true, this.gameObject);
            itemRigidbody.detectCollisions = false;
        }
    }

}
