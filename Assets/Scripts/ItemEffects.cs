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
    public GameObject itemReference;

    public int maxItemsEquipped;

    private int currentChildrenCheck;
    private int newChildrenCheck;

    private float walkSpeedConstant, slideSpeedConstant, dodgeSpeedConstant, damageConstant, armorConstant, dodgeCountConstant, jumpCountConstant;

    private float valueMultiplier;
    private const float multiplierConstant = 1;

    private void Awake()
    {
        walkSpeedConstant = movementScript.staticWalkSpeed;
        slideSpeedConstant = movementScript.slideBoostSpeed;
        dodgeSpeedConstant = movementScript.dodgeSpeed;
        damageConstant = weaponScript.damage;
        armorConstant = healthScript.armor;
        dodgeCountConstant = movementScript.maxDodgeCharges;
        jumpCountConstant = movementScript.staticAmountOfJumps;
        currentChildrenCheck = itemStorage.childCount;
        iteratePerItem();
        Debug.Log(walkSpeedConstant);
    }

    private void Update()
    {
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
            Debug.Log(Multiply(walkSpeedConstant, script.movespeedMultiplier, valueMultiplier));
            movementScript.staticWalkSpeed = Multiply(walkSpeedConstant, script.movespeedMultiplier, valueMultiplier);
            movementScript.slideBoostSpeed = Multiply(slideSpeedConstant, script.movespeedMultiplier, valueMultiplier);
            movementScript.dodgeSpeed = Multiply(dodgeSpeedConstant, script.movespeedMultiplier, valueMultiplier);
        }

        if (script.damageMultiplier != 0 || valueMultiplier > 1)
        {
            weaponScript.damage = Multiply(damageConstant, script.damageMultiplier, valueMultiplier);
        }

        if (script.flatArmorAddition != 0 || valueMultiplier > 1)
        {
            healthScript.armor = Difference(armorConstant, script.flatArmorAddition, valueMultiplier);
        }

        if (script.flatDamageAddition != 0 || valueMultiplier > 1)
        {
            weaponScript.damage = Difference(damageConstant, script.flatDamageAddition, valueMultiplier);
        }

        if (script.flatMovespeedAddition != 0 || valueMultiplier > 1)
        {
            movementScript.staticWalkSpeed = Difference(walkSpeedConstant, script.flatMovespeedAddition, valueMultiplier);
            movementScript.slideBoostSpeed = Difference(slideSpeedConstant, script.flatMovespeedAddition, valueMultiplier);
            movementScript.dodgeSpeed = Difference(dodgeSpeedConstant, script.flatMovespeedAddition, valueMultiplier);
        }

        if (script.armorMultiplier != 0 || valueMultiplier > 1)
        {
            healthScript.armor = Multiply(armorConstant, script.armorMultiplier, valueMultiplier);
        }

        if (script.flatArmorAddition != 0 || valueMultiplier > 1)
        {
            healthScript.armor = Difference(armorConstant, script.flatArmorAddition, valueMultiplier);
        }

        if (script.extraDodges != 0 || valueMultiplier > 1)
        {
            movementScript.maxDodgeCharges = Difference(dodgeCountConstant, script.extraDodges, valueMultiplier);
        }

        if (script.extraJumps != 0 || valueMultiplier > 1)
        {
            movementScript.staticAmountOfJumps = Difference(jumpCountConstant, script.extraJumps, valueMultiplier);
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

    public void iteratePerItem()
    {
        for (int i = 0; i < itemStorage.childCount; i++)
        {
            ChangeValues(itemStorage.GetChild(i));
        }

        if(itemStorage.childCount <= 0)
        {
            ChangeValues(itemReference.transform);
        }
    }

    public void moveBetweenItemStorages(Transform itemToMove, bool moveToActiveStorage)
    {
        if (moveToActiveStorage && itemStorage.childCount < maxItemsEquipped)
        {
            itemToMove.SetParent(itemStorageGameObject.transform, true);
        }
        else
        {
            itemToMove.SetParent(nonActiveItemStorageGameObject.transform, true);
        }
    }
}