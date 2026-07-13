using UnityEngine;

public class ItemEffects : MonoBehaviour
{
    public playerMovement movementScript;
    public confidence confidenceScript;
    public playerHealth healthScript;
    public weapon weaponScript;
    public Transform itemStorage;

    private void Awake()
    { 
        for (int i = 0; i < itemStorage.childCount; i++)
        {

        }
    }

    private void ChangeValues()
    {

    }
}
