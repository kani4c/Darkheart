using TMPro;
using UnityEngine;

public class confidenceUI : MonoBehaviour
{
    public confidence confidenceScript;
    public TextMeshProUGUI textMeshProComponent;
    public TextMeshProUGUI textMeshProComponentForLevel;

    public string textForLevel0;
    public string textForLevel1;
    public string textForLevel2;
    public string textForLevel3;
    public string textForLevelMAX;

    private const float confidenceRequirementFor1 = 75f;
    private const float confidenceRequirementFor2 = 150f;
    private const float confidenceRequirementFor3 = 225f;
    private const float confidenceRequirementForMAX = 300f;

    public void updateConfidenceUI(float confidence)
    {
        textMeshProComponent.text = confidence.ToString();
        switch (confidence)
        {
            case >= confidenceRequirementFor1 when confidence < confidenceRequirementFor2:
                textMeshProComponentForLevel.text = textForLevel1;
                break;
            case >= confidenceRequirementFor2 when confidence < confidenceRequirementFor3:
                textMeshProComponentForLevel.text = textForLevel2;
                break;
            case >= confidenceRequirementFor3 when confidence < confidenceRequirementForMAX:
                textMeshProComponentForLevel.text = textForLevel3;
                break;
            case >= confidenceRequirementForMAX:
                textMeshProComponentForLevel.text = textForLevelMAX;
                break;
            case < confidenceRequirementFor1:
                textMeshProComponentForLevel.text = textForLevel0;
                break;
        }
    }
}
