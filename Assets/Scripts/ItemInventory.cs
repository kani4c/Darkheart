using System;
using Unity.VisualScripting;
using UnityEngine;

public class ItemInventory : MonoBehaviour
{
    public CapsuleCollider hitBox;
    public Transform itemStorage;
    public Array[] itemInventory;

    private void Awake()
    {
        for (int i = 0; i < itemStorage.childCount; i++)
        {
            ItemCreation(itemStorage.GetChild(i));
        }
    }

    private void ItemCreation(Transform item)
    {
        //String[] [variable contents would go here as the name]
        ItemTemplate itemScript = item.GetComponent<ItemTemplate>();
    }
} 
