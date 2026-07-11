using TMPro;
using UnityEngine;

public class confidenceUI : MonoBehaviour
{
    public confidence confidenceScript;
    public TextMeshProUGUI textMeshProComponent;
    public TextMeshProUGUI textMeshProComponentForLevel;

    private const float confidenceRequirementFor1 = 75f;
    private const float confidenceRequirementFor2 = 150f;
    private const float confidenceRequirementFor3 = 225f;
    private const float confidenceRequirementForMAX = 300f;

    public void updateConfidenceUI(float confidence)
    {
        textMeshProComponent.text = confidence.ToString();
        //switch (confidence)
        //{
        //    case confidenceRequirementFor1
        //}
    }
}
