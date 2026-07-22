using UnityEngine;

public class AddRemoveItems : MonoBehaviour
{
    public GameObject dragDropUI;
    public Canvas canvas;

    public void addOrRemoveItem(bool add, GameObject uiObject, GameObject item)
    {
        if (add)
        {
            GameObject newUI = Instantiate(uiObject, dragDropUI.transform);
            DragDrop script = newUI.GetComponent<DragDrop>();
            script.canvas = canvas;
            script.correspondingItem = item;
        }
        else
        {

        }
    }
}
