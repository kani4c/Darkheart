using Unity.VisualScripting;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public Transform parentTransform;
    private GameObject correspondingUITemplate;
    public Transform itemStorage;
    public CapsuleCollider hitBox;
    public MeshRenderer render;
    public ItemEffects itemEffectsScript;
    public ItemTemplate ItemTemplate;
    public AddRemoveItems addRemoveItems;
    public Rigidbody itemRigidbody;
    private int playerLayer = 6;
    private bool isPickedUp = false;

    private void Awake()
    {
        correspondingUITemplate = ItemTemplate.uiTemplate;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == playerLayer || !isPickedUp)
        {
            ItemTemplate UI = parentTransform.GetComponent<ItemTemplate>();
            render.enabled = false;
            itemEffectsScript.moveBetweenItemStorages(this.gameObject.transform, true);
            isPickedUp = true;
            addRemoveItems.addOrRemoveItem(true, correspondingUITemplate, this.gameObject);
            itemRigidbody.detectCollisions = false;
        }
    }

}
