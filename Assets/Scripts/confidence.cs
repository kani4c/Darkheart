using UnityEngine;

public class confidence : MonoBehaviour
{
    public enemyAI enemyAIScript;
    public weapon weaponScript;

    public float totalConfidence = 0;
    public int totalConfidenceCap;
    public int confidenceLevel;
    public bool adjustConvidenceLevel = false;

    private const float confidenceRequirementFor1 = 75f;
    private const float confidenceRequirementFor2 = 150f;
    private const float confidenceRequirementFor3 = 225f;
    private const float confidenceRequirementForMAX = 300f;
    public float fireRateIncreaseForConfidenceLevel1;
    public float fireRateIncreaseForConfidenceLevel2;
    public float fireRateIncreaseForConfidenceLevel3;
    public float fireRateIncreaseForConfidenceLevelMAX;
    private float fireRateLevel1;
    private float fireRateLevel2;
    private float fireRateLevel3;
    private float fireRateLevelMAX;

    public float confidenceDecayedPerSecond;
    public float secondsPerDecay;
    private float timeDecayStarted = 0;
    private float timeSinceLastDecay;
    private bool isDecaying;

    public float timeBetweenShootingConfidence;
    private float timeBetweenShootingStatic;




    private void Awake()
    {
        timeBetweenShootingConfidence = weaponScript.timeBetweenShooting;
        timeBetweenShootingStatic = weaponScript.timeBetweenShooting;
        fireRateLevel1 = timeBetweenShootingConfidence - (timeBetweenShootingConfidence) * fireRateIncreaseForConfidenceLevel1;
        fireRateLevel2 = timeBetweenShootingConfidence - (timeBetweenShootingConfidence) * fireRateIncreaseForConfidenceLevel2;
        fireRateLevel3 = timeBetweenShootingConfidence - (timeBetweenShootingConfidence) * fireRateIncreaseForConfidenceLevel3;
        fireRateLevelMAX = timeBetweenShootingConfidence - (timeBetweenShootingConfidence) * fireRateIncreaseForConfidenceLevelMAX;
    }

    public void addConfidence(int confidenceReward)
    {
        if (totalConfidence < totalConfidenceCap)
        {
            if ((totalConfidence + confidenceReward) >= totalConfidenceCap)
            {
                totalConfidence = totalConfidenceCap;
                adjustConvidenceLevel = true;
                isDecaying = true;
            }
            else
            {
                totalConfidence = totalConfidence + confidenceReward;
                adjustConvidenceLevel = true;
                isDecaying = true;
            }
        }
        else
        {
            totalConfidence = totalConfidenceCap;
            adjustConvidenceLevel = true;
            isDecaying = true;
        }
    }

    private void decay()
    {
        if (totalConfidence > 0)
        {
            totalConfidence = totalConfidence - confidenceDecayedPerSecond;
        }
    }

    private void Update()
    {
        if (isDecaying)
        {
            if(timeDecayStarted == 0)
            {
                timeDecayStarted = Time.time;
            }
            timeSinceLastDecay = Time.time - timeDecayStarted;
            if (timeSinceLastDecay >= secondsPerDecay)
            {
                if(totalConfidence < totalConfidenceCap)
                {
                    totalConfidence = totalConfidence - confidenceDecayedPerSecond;
                    timeDecayStarted = 0;
                }
                if (totalConfidence <= 0)
                {
                    totalConfidence = 0;
                    isDecaying = false;
                }
            }
        }

        if (adjustConvidenceLevel)
        {
            switch (totalConfidence)
            {
                case confidenceRequirementFor1:
                    timeBetweenShootingConfidence = fireRateLevel1;
                    adjustConvidenceLevel = false;
                    break;
                case confidenceRequirementFor2:
                    timeBetweenShootingConfidence = fireRateLevel2;
                    adjustConvidenceLevel = false;
                    break;
                case confidenceRequirementFor3:
                    timeBetweenShootingConfidence = fireRateLevel3;
                    adjustConvidenceLevel = false;
                    break;
                case confidenceRequirementForMAX:
                    timeBetweenShootingConfidence = fireRateLevelMAX;
                    adjustConvidenceLevel = false;
                    break;
                default:
                    timeBetweenShootingConfidence = timeBetweenShootingStatic;
                    adjustConvidenceLevel = false;
                    break;
            }
        }
    }
}
