//Credit to Code Monkey for initial script
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemSlot : MonoBehaviour, IDropHandler
{
    public bool occupied = false; //use later at some point

    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log(eventData);
        if(eventData.pointerDrag != null)
        {
            eventData.pointerDrag.GetComponent<RectTransform>().anchoredPosition = GetComponent<RectTransform>().anchoredPosition;
        }
    }
}
