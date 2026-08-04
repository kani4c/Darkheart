//Credit to Code Monkey for initial script
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemSlot : MonoBehaviour, IDropHandler
{
    public ItemEffects ItemEffects;
    public bool occupied = false; //use later at some point
    public bool active = false;

    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log(eventData);
        if(eventData.pointerDrag != null)
        {
            Debug.Log(eventData.pointerDrag);
            eventData.pointerDrag.GetComponent<RectTransform>().anchoredPosition = GetComponent<RectTransform>().anchoredPosition;
        }

        if (active)
        {
            ItemEffects.moveBetweenItemStorages(eventData.pointerDrag.GetComponent<DragDrop>().correspondingItem.transform,true);
        }
        else
        {
            ItemEffects.moveBetweenItemStorages(eventData.pointerDrag.GetComponent<DragDrop>().correspondingItem.transform, false);
        }
    }
}
