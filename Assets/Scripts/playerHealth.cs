using TMPro;
using UnityEngine;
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
    public float armor;
    public float percentageReductionPerUnitOfArmor;
    private float healthRegen;
    public float healthRegenPerSecondConfidenceLevel1, healthRegenPerSecondConfidenceLevel2, healthRegenPerSecondConfidenceLevel3, healthRegenPerSecondConfidenceLevelMAX;
    private bool isDead = false;

    public void Awake()
    {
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

    public void Update()
    {
        if (isDead)
        {
            movementScript.walkSpeed = 0;
            movementScript.lookSpeed = 0;
        }
    }
}