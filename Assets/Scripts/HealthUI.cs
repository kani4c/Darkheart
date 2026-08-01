using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    public playerHealth playerHealthScript;
    public TextMeshProUGUI textMeshProComponent;
    private float health;

    public void Awake()
    {
        changeText();
    }

    public void changeText()
    {
        health = playerHealthScript.health;
        if (health > 0)
        {
            textMeshProComponent.text = health.ToString();
        }
        else
        {
            textMeshProComponent.text = 0.ToString();
        }
    }
}