using NUnit.Framework.Constraints;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class playerHealth : MonoBehaviour
{
    public enemyAI enemyScript;
    public projectileAge projectileScript;
    public confidence confidenceScript;
    public playerMovement movementScript;
    public HealthUI healthUIScript;
    public RawImage deathIcon;
    public TextMeshProUGUI deathText;

    public float health;
    private float maxHealthStatic;
    public float armor;
    public float percentageReductionPerUnitOfArmor;
    public float regenerationMultiplierForLevel1, regenerationMultiplierForLevel2, regenerationMultiplierForLevel3, regenerationMultiplierForLevelMAX;
    private float healthRegenPerSecondConfidenceLevel1, healthRegenPerSecondConfidenceLevel2, healthRegenPerSecondConfidenceLevel3, healthRegenPerSecondConfidenceLevelMAX;
    private bool isDead = false;

    public float regenerationAmount;
    private float internalRegenerationAmount;
    public float regenerationIntervalInSeconds;
    public float delayTillRegen;
    private float timeStartedRegenerating;
    private float timeOfLastRegen;
    private bool beginRegenerationIntervals = false;
    private bool isRegenerating = false;
    private int confidenceLevel;

    public void Awake()
    {
        healthRegenPerSecondConfidenceLevel1 = (regenerationAmount * regenerationMultiplierForLevel1);
        healthRegenPerSecondConfidenceLevel2 = (regenerationAmount * regenerationMultiplierForLevel2);
        healthRegenPerSecondConfidenceLevel3 = (regenerationAmount * regenerationMultiplierForLevel3);
        healthRegenPerSecondConfidenceLevelMAX = (regenerationAmount * regenerationMultiplierForLevelMAX);

        maxHealthStatic = health;
        deathIcon.enabled = false;
        deathText.enabled = false;
    }

    public void takeDamage(float damage)
    {
        if (!movementScript.isInvincible)
        {
            health = health - (damage - (damage * (armor * percentageReductionPerUnitOfArmor)));
            healthUIScript.changeText();
            if (health <= 0)
            {
                isDead = true;
                deathIcon.enabled = true;
                deathText.enabled = true;
            }
        }
    }

    private void regenerateHealth()
    {
        if (health < maxHealthStatic && !isRegenerating)
        {
            isRegenerating = true;
            timeStartedRegenerating = Time.time;
        }
        else
        {
            if (Time.time >= timeStartedRegenerating + delayTillRegen)
            {
                if (!beginRegenerationIntervals)
                {
                    timeOfLastRegen = Time.time;
                    health = health + calculateRegenerationAmount();
                    beginRegenerationIntervals = true;
                    healthUIScript.changeText();
                    if(health >= maxHealthStatic)
                    {
                        health = maxHealthStatic;
                        timeStartedRegenerating = 0;
                        isRegenerating = false;
                        healthUIScript.changeText();
                    }
                }
                else
                {
                    if (Time.time >= timeOfLastRegen + regenerationIntervalInSeconds)
                    {
                        beginRegenerationIntervals = false;
                        healthUIScript.changeText();
                    }
                }
            }

        }
    }

    private float calculateRegenerationAmount()
    {
        confidenceLevel = confidenceScript.confidenceLevel;
        switch (confidenceLevel)
        {
            case 0:
                internalRegenerationAmount = regenerationAmount;
                break;
            case 1:
                internalRegenerationAmount = regenerationAmount * regenerationMultiplierForLevel1;
                break;
            case 2:
                internalRegenerationAmount = regenerationAmount * regenerationMultiplierForLevel2;
                break;
            case 3:
                internalRegenerationAmount = regenerationAmount * regenerationMultiplierForLevel3;
                break;
            case 4:
                internalRegenerationAmount = regenerationAmount * regenerationMultiplierForLevelMAX;
                break;
        }

        return internalRegenerationAmount;
    }

    public void Update()
    {
        regenerateHealth();
        if (isDead)
        {
            movementScript.walkSpeed = 0;
            movementScript.lookSpeed = 0;
        }
    }
}