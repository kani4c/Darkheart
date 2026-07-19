using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIControls : MonoBehaviour
{
    //public GameObject InventoryText;
    //public TextMeshProUGUI textRenderer;
    //public Button moveAllButton;
    //public Image buttonRenderer;
    private bool menuIsOpen = false;

    private void Awake()
    {
        //textRenderer.enabled = false;
        //moveAllButton.enabled = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab) && !menuIsOpen)
        {
            UnityEngine.Cursor.lockState = CursorLockMode.Confined;
            //OpenInventory(true);
            //menuIsOpen = true;
        }
        else
            if (Input.GetKeyDown(KeyCode.Tab) && menuIsOpen)
            {
                UnityEngine.Cursor.lockState = CursorLockMode.Locked;
                //OpenInventory(false);
                //menuIsOpen = false;
            }
    }

    private void OpenInventory(bool menuWillOpen)
    {
        if (menuWillOpen)
        {
            //textRenderer.enabled = true;
            //buttonRenderer.enabled = true;
        }
        else
        {
            //textRenderer.enabled = false;
            //buttonRenderer.enabled = false;
        }
    }
}
