using Unity.Hierarchy;
using UnityEngine;

public class ItemTemplate : MonoBehaviour
{
    public string description;
    [Header("Base stats")]
    public float damageMultiplier;
    public int flatDamageAddition;
    public float movespeedMultiplier;
    public int flatMovespeedAddition;
    public float armorMultiplier;
    public int flatArmorAddition;
    [Header("Movement")]
    public int extraDodges;
    [Header("Explosions")]
    public bool makeExplode = false;
    public bool chainExplosion = false;
    public float chainExplosionChance;
    [Header("Healing")]
    public float lifeStealPercentage;
    public float confidenceRegenDifference;
    [Header("Revives")]
    public bool undying = false;
    public int undyingCharges;
    [Header("Other")]
    public float multiplierScale; //For items that multiplies the values for other items
    
}
