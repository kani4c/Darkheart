using UnityEngine;
using UnityEngine.Windows.Speech;

public class GeneralFunctions : MonoBehaviour
{
    //This script is to be used to consolidate functions that are used across multiple scripts
    //Currently here is some instances of code I think could be consolidated here:
    //A time delay in seconds
    //
    //There are not any in here currently but in the future this *should* be used

    private float returnValueConfidenceMultiplierCalculation;

    public float confidenceMultiplierCalculation(int confidenceLevel, float valueToMultiply, float multiplierLevel1, float multiplierLevel2, float multiplierLevel3, float multiplierLevelMAX)
    {
        switch (confidenceLevel)
        {
            case 0:
                returnValueConfidenceMultiplierCalculation = valueToMultiply;
                break;
            case 1:
                returnValueConfidenceMultiplierCalculation = valueToMultiply * multiplierLevel1;
                break;
            case 2:
                returnValueConfidenceMultiplierCalculation = valueToMultiply * multiplierLevel2;
                break;
            case 3:
                returnValueConfidenceMultiplierCalculation = valueToMultiply * multiplierLevel3;
                break;
            case 4:
                returnValueConfidenceMultiplierCalculation = valueToMultiply * multiplierLevelMAX;
                break;
        }
        return returnValueConfidenceMultiplierCalculation;
    }
}
