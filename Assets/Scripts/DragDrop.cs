//Credit to Code Monkey for initial script
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

public class DragDrop : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    [SerializeField] public Canvas canvas;
    public GameObject correspondingItem;
    public float transparencyWhenBeginningDrag;
    public float transparencyWhenEndingDrag;
    private Vector3 savedPosition;

    public string currentItemSlot;

    private RectTransform rectTransform;
    public CanvasGroup canvasGroup;
    public bool occupyingSlot;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        occupyingSlot = false;
        savedPosition = rectTransform.position;
        canvasGroup.alpha = transparencyWhenBeginningDrag;
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = transparencyWhenEndingDrag;
        canvasGroup.blocksRaycasts = true;
        Debug.Log(findClosestTarget("itemSlot"));
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log(occupyingSlot);
    }

    public void sendToOriginalPosition()
    {
        rectTransform.position = savedPosition;
    }

    GameObject findClosestTarget(string Target)
    {
        Vector3 position = transform.position;
        return GameObject.FindGameObjectsWithTag(Target)
            .OrderBy(o => (o.transform.position - position).sqrMagnitude)
            .FirstOrDefault();
    }

}
