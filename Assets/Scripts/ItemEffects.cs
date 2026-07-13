using UnityEngine;

public class ItemEffects : MonoBehaviour
{
    public playerMovement movementScript;
    public confidence confidenceScript;
    public playerHealth healthScript;
    public weapon weaponScript;
    public Transform itemStorage;

    private float walkSpeed;
    private float slideSpeed;
    private float dodgeSpeed;
    private int dodgeCount;
    private int jumpCount;

    private float damage;

    private float armor;

    private float valueMultiplier;

    private void Awake()
    {
        for (int i = 0; i < itemStorage.childCount; i++)
        {
            ChangeValues(itemStorage.GetChild(i));
        }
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

        if (script.damageMultiplier != 0)
        {
            weaponScript.damage = Multiply(weaponScript.damage, script.damageMultiplier, valueMultiplier);
        }

        if (script.flatArmorAddition != 0)
        {
            healthScript.armor = Difference(healthScript.armor, script.flatArmorAddition);
        }

        if (script.flatDamageAddition != 0)
        {
            //weaponScript.damage = Difference();
        }

        if (script.flatMovespeedAddition != 0)
        {

        }

        if (script.armorMultiplier != 0)
        {

        }

        if (script.flatArmorAddition != 0)
        {

        }

        if (script.extraDodges != 0)
        {

        }

        if (script.makeExplode)
        {
            if (script.chainExplosion)
            {

            }
        }

        if (script.lifeStealPercentage != 0)
        {

        }

        if (script.confidenceRegenDifference != 0)
        {

        }

        if (script.undying)
        {

        }
    }

    private float Multiply(float stat, float itemMultiplier, float valueMultiplier)
    {
        float returnValue = stat * ((itemMultiplier) * valueMultiplier);
        return returnValue;
    }

    private float Difference(float stat, float differentiator)
    {
        float returnValue = stat - differentiator;
        return returnValue;
    }
}
