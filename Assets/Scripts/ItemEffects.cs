using UnityEngine;

public class ItemEffects : MonoBehaviour
{
    public playerMovement movementScript;
    public confidence confidenceScript;
    public playerHealth healthScript;
    public weapon weaponScript;
    public Transform itemStorage;
    public Transform nonActiveItemStorage;
    public GameObject itemStorageGameObject;
    public GameObject nonActiveItemStorageGameObject;

    public int maxItemsEquipped;

    private int currentChildrenCheck;
    private int newChildrenCheck;

    public bool test = false; //Remove later
    public Transform test2; //Remove later

    private float valueMultiplier;

    private void Awake()
    {
        currentChildrenCheck = itemStorage.childCount;
        iteratePerItem();
    }

    private void Update()
    {
        if (test)
        {
            moveBetweenItemStorages(test2, false);
        }

        newChildrenCheck = itemStorage.childCount;
        if(newChildrenCheck != currentChildrenCheck)
        {
            iteratePerItem();
        }
        currentChildrenCheck = newChildrenCheck;
    }

    private void ChangeValues(Transform item)
    {
        ItemTemplate script = item.GetComponent<ItemTemplate>();
        valueMultiplier = script.multiplierScale;

        if (script.movespeedMultiplier != 0)
        {
            movementScript.staticWalkSpeed = Multiply(movementScript.staticWalkSpeed, script.movespeedMultiplier, valueMultiplier);
            movementScript.slideBoostSpeed = Multiply(movementScript.slideBoostSpeed, script.movespeedMultiplier, valueMultiplier);
            movementScript.dodgeSpeed = Multiply(movementScript.dodgeSpeed, script.movespeedMultiplier, valueMultiplier);
        }

        if (script.damageMultiplier != 0 || valueMultiplier > 1)
        {
            weaponScript.damage = Multiply(weaponScript.damage, script.damageMultiplier, valueMultiplier);
        }

        if (script.flatArmorAddition != 0 || valueMultiplier > 1)
        {
            healthScript.armor = Difference(healthScript.armor, script.flatArmorAddition, valueMultiplier);
        }

        if (script.flatDamageAddition != 0 || valueMultiplier > 1)
        {
            weaponScript.damage = Difference(weaponScript.damage, script.flatDamageAddition, valueMultiplier);
        }

        if (script.flatMovespeedAddition != 0 || valueMultiplier > 1)
        {
            movementScript.staticWalkSpeed = Difference(movementScript.staticWalkSpeed, script.flatMovespeedAddition, valueMultiplier);
            movementScript.slideBoostSpeed = Difference(movementScript.slideBoostSpeed, script.flatMovespeedAddition, valueMultiplier);
            movementScript.dodgeSpeed = Difference(movementScript.dodgeSpeed, script.flatMovespeedAddition, valueMultiplier);
        }

        if (script.armorMultiplier != 0 || valueMultiplier > 1)
        {
            healthScript.armor = Multiply(healthScript.armor, script.armorMultiplier, valueMultiplier);
        }

        if (script.flatArmorAddition != 0 || valueMultiplier > 1)
        {
            healthScript.armor = Difference(healthScript.armor, script.flatArmorAddition, valueMultiplier);
        }

        if (script.extraDodges != 0 || valueMultiplier > 1)
        {
            movementScript.maxDodgeCharges = Difference(movementScript.dodgeCharges, script.extraDodges, valueMultiplier);
        }

        if (script.extraJumps != 0 || valueMultiplier > 1)
        {
            movementScript.staticAmountOfJumps = Difference(movementScript.staticAmountOfJumps, script.extraJumps, valueMultiplier);
        }

        if (script.makeExplode)
        {
            if (script.chainExplosion)
            {
                //Will finish later
            }
        }

        if (script.lifeStealPercentage != 0 || valueMultiplier > 1)
        {
            //Will finish later
        }

        if (script.confidenceRegenDifference != 0 || valueMultiplier > 1)
        {
            //Will finish later
        }

        if (script.undying || valueMultiplier > 1)
        {
            //Will finish later
        }
    }

    private float Multiply(float stat, float itemMultiplier, float valueMultiplier)
    {
        float returnValue = stat * ((itemMultiplier) * valueMultiplier);
        return returnValue;
    }

    private float Difference(float stat, float differentiator, float valueMultiplier)
    {
        float returnValue = (stat + differentiator) * valueMultiplier;
        return returnValue;
    }

    private void iteratePerItem()
    {
        for (int i = 0; i < itemStorage.childCount; i++)
        {
            ChangeValues(itemStorage.GetChild(i));
        }
    }

    public void moveBetweenItemStorages(Transform itemToMove, bool moveToActiveStorage)
    {
        if (moveToActiveStorage && itemStorage.childCount < maxItemsEquipped)
        {
            itemToMove.SetParent(itemStorageGameObject.transform);
        }
        else
        {
            itemToMove.SetParent(nonActiveItemStorageGameObject.transform);
        }
    }
}