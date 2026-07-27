using UnityEngine;

public class ItemStorageChildCheck : MonoBehaviour
{
    public ItemEffects ItemEffects;

    private void OnTransformChildrenChanged()
    {
        ItemEffects.iteratePerItem();
    }
}
