using Unity.Hierarchy;
using UnityEngine;

public class ItemTemplate : MonoBehaviour
{
    public GameObject uiTemplate;
    public string description;
    [Header("Base stats")]
    public float damageMultiplier;
    public float flatDamageAddition;
    public float movespeedMultiplier;
    public float flatMovespeedAddition;
    public float armorMultiplier;
    public float flatArmorAddition;
    [Header("Movement")]
    public float extraDodges;
    public float extraJumps;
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
