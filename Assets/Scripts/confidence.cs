using Unity.VisualScripting;
using UnityEngine;

public class confidence : MonoBehaviour
{
    public enemyAI enemyAIScript;
    public weapon weaponScript;

    private float totalConfidence = 0;
    public int totalConfidenceCap;
    public int confidenceLevel;
    private const float confidenceRequirementFor1 = 75f;
    private const float confidenceRequirementFor2 = 150f;
    private const float confidenceRequirementFor3 = 225f;
    private const float confidenceRequirementForMAX = 300f;
    public float fireRateIncreaseForConfidenceLevel1;
    public float fireRateIncreaseForConfidenceLevel2;
    public float fireRateIncreaseForConfidenceLevel3;
    public float fireRateIncreaseForConfidenceLevelMAX;

    private float timeDecayStarted;
    private float timeSinceLastDecay;

    private float timeBetweenShooting;

    private void Awake()
    {
        timeBetweenShooting = weaponScript.timeBetweenShooting;
    }

    public void addConfidence(int confidenceReward)
    {
        if(totalConfidence < totalConfidenceCap)
        {
            if ((totalConfidence + confidenceReward) >= totalConfidenceCap)
            {
                totalConfidence = totalConfidenceCap;
            }
            else
            {
                totalConfidence = totalConfidence + confidenceReward;
            }
        }
        else
        {
            totalConfidence = totalConfidenceCap;
        }
    }

    private void Update()
    {
        switch (totalConfidence)
        {
            case confidenceRequirementFor1:
                timeBetweenShooting = timeBetweenShooting - (timeBetweenShooting)*fireRateIncreaseForConfidenceLevel1;
                break;
            case confidenceRequirementFor2:
                timeBetweenShooting = timeBetweenShooting - (timeBetweenShooting) * fireRateIncreaseForConfidenceLevel2;
                break;
            case confidenceRequirementFor3:
                timeBetweenShooting = timeBetweenShooting - (timeBetweenShooting) * fireRateIncreaseForConfidenceLevel3;
                break;
            case confidenceRequirementForMAX:
                timeBetweenShooting = timeBetweenShooting - (timeBetweenShooting) * fireRateIncreaseForConfidenceLevelMAX;
                break;
            default:
                break;

        }
    }
}
