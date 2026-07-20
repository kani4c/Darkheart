using UnityEngine;
using UnityEngine.UI;

public class UIControls : MonoBehaviour
{
    public Transform canvas;
    public playerMovement movementScript;
    private bool menuIsOpen = false;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab) && !menuIsOpen)
        {
            UnityEngine.Cursor.lockState = CursorLockMode.Confined;
            makeUiVisible(true);
            menuIsOpen = true;
        }
        else
            if (Input.GetKeyDown(KeyCode.Tab) && menuIsOpen)
            {
                UnityEngine.Cursor.lockState = CursorLockMode.Locked;
                makeUiVisible(false);
                menuIsOpen = false;
            }
    }

    private void makeUiVisible(bool onOrOff)
    {
        if (onOrOff)
        {
            movementScript.canMove = false;
        }
        else
        {
            movementScript.canMove = true;
        }

        for (int i = 0; i < canvas.childCount; i++)
        {
            Transform objectToCheck;
            objectToCheck = canvas.GetChild(i);
            Debug.Log(objectToCheck);

            if (objectToCheck.CompareTag("invisibleUIOnAwake"))
            {
                Debug.Log(objectToCheck);
                for (int a = 0; a < objectToCheck.childCount; a++)
                {
                    Transform uiElementToCheck;
                    uiElementToCheck = objectToCheck.GetChild(a);
                    Debug.Log(uiElementToCheck);
                    RawImage renderer;
                    renderer = uiElementToCheck.GetComponent<RawImage>();
                    Debug.Log(renderer);
                    renderer.enabled = onOrOff;
                    Debug.Log(renderer.enabled);
                }
            }
        }
    }
}
