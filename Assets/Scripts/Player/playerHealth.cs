using UnityEngine;
using UnityEngine.UI;

public class playerHealth : MonoBehaviour
{
    public enemyAI enemyScript;
    public projectileAge projectileScript;
    public confidence confidenceScript;
    public RawImage deathIcon;

    public float health;
    public float armor;
    public float percentageReductionPerUnitOfArmor;
    private float healthRegen;
    public float healthRegenPerSecondConfidenceLevel1, healthRegenPerSecondConfidenceLevel2, healthRegenPerSecondConfidenceLevel3, healthRegenPerSecondConfidenceLevelMAX;
    private bool isDead = false;

    public void Awake()
    {
        deathIcon.enabled = false;
    }

    public void takeDamage(float damage)
    {
        health = health - (damage - (damage * (armor * percentageReductionPerUnitOfArmor)));
        if (health <= 0)
        {
            isDead = true;
            deathIcon.enabled = true;
        }
    }

    public void Update()
    {
        
    }
}