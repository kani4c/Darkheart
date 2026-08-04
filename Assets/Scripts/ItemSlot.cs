//Credit to Code Monkey for initial script
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemSlot : MonoBehaviour, IDropHandler
{
    public ItemEffects ItemEffects;
    public GameObject item;
    public bool occupied = false;
    public bool active = false;

    public void OnDrop(PointerEventData eventData)
    {
        if (!occupied)
        {
            if (eventData.pointerDrag != null)
            {
                item = eventData.pointerDrag;
                item.GetComponent<RectTransform>().anchoredPosition = GetComponent<RectTransform>().anchoredPosition;
                item.GetComponent<DragDrop>().occupyingSlot = true;
                occupied = true;
            }

            if (active)
            {
                ItemEffects.moveBetweenItemStorages(item.GetComponent<DragDrop>().correspondingItem.transform, true);
            }
            else
            {
                ItemEffects.moveBetweenItemStorages(item.GetComponent<DragDrop>().correspondingItem.transform, false);
            }
        }
    }
}
