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

    public float timeBetweenShootingConfidence;
    public bool fireRateLoaded = false;

    private void Awake()
    {
        timeBetweenShootingConfidence = weaponScript.timeBetweenShooting;
        fireRateLoaded = true;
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
                timeBetweenShootingConfidence = timeBetweenShootingConfidence - (timeBetweenShootingConfidence) *fireRateIncreaseForConfidenceLevel1;
                break;
            case confidenceRequirementFor2:
                timeBetweenShootingConfidence = timeBetweenShootingConfidence - (timeBetweenShootingConfidence) * fireRateIncreaseForConfidenceLevel2;
                break;
            case confidenceRequirementFor3:
                timeBetweenShootingConfidence = timeBetweenShootingConfidence - (timeBetweenShootingConfidence) * fireRateIncreaseForConfidenceLevel3;
                break;
            case confidenceRequirementForMAX:
                timeBetweenShootingConfidence = timeBetweenShootingConfidence - (timeBetweenShootingConfidence) * fireRateIncreaseForConfidenceLevelMAX;
                break;
            default:
                break;

        }
    }
}
