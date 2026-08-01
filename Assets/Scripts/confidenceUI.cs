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

    private const float CONFIDENCEREQUIREMENTFOR1 = 75f;
    private const float CONFIDENCEREQUIREMENTFOR2 = 150f;
    private const float CONFIDENCEREQUIREMENTFOR3 = 225f;
    private const float CONFIDENCEREQUIREMENTFORMAX = 300f;

    public void updateConfidenceUI(float confidence)
    {
        textMeshProComponent.text = confidence.ToString();
        switch (confidence)
        {
            case >= CONFIDENCEREQUIREMENTFOR1 when confidence < CONFIDENCEREQUIREMENTFOR2:
                textMeshProComponentForLevel.text = textForLevel1;
                break;
            case >= CONFIDENCEREQUIREMENTFOR2 when confidence < CONFIDENCEREQUIREMENTFOR3:
                textMeshProComponentForLevel.text = textForLevel2;
                break;
            case >= CONFIDENCEREQUIREMENTFOR3 when confidence < CONFIDENCEREQUIREMENTFORMAX:
                textMeshProComponentForLevel.text = textForLevel3;
                break;
            case >= CONFIDENCEREQUIREMENTFORMAX:
                textMeshProComponentForLevel.text = textForLevelMAX;
                break;
            case < CONFIDENCEREQUIREMENTFOR1:
                textMeshProComponentForLevel.text = textForLevel0;
                break;
        }
    }
}
