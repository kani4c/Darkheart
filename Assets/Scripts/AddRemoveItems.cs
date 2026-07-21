using UnityEngine;

public class AddRemoveItems : MonoBehaviour
{
    public GameObject dragDropUI;

    public void addOrRemoveItem(bool add, GameObject uiObject)
    {
        if (add)
        {
            GameObject newUI = Instantiate(uiObject, dragDropUI.transform);
        }
        else
        {

        }
    }
}
