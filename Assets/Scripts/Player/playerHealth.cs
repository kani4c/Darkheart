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
    private float healthRegen;
    public float healthRegenPerSecondConfidenceLevel1, healthRegenPerSecondConfidenceLevel2, healthRegenPerSecondConfidenceLevel3, healthRegenPerSecondConfidenceLevelMAX;

    public void Awake()
    {
        deathIcon.enabled = false;
    }

    public void takeDamage(float damage)
    {

    }

    public void Update()
    {

    }
}