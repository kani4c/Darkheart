using UnityEngine;

public class confidence : MonoBehaviour
{
    public enemyAI enemyAIScript;
    public weapon weaponScript;
    public confidenceUI confidenceUI;

    public float totalConfidence = 0;
    public int totalConfidenceCap;
    public bool adjustConvidenceLevel = false;
    private bool isMaxConfidence = false;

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
        InitializeFireRate(weaponScript.timeBetweenShooting);
    }

    public void addConfidence(int confidenceReward)
    {
        if (totalConfidence < totalConfidenceCap)
        {
            isMaxConfidence = false;
            if ((totalConfidence + confidenceReward) >= totalConfidenceCap)
            {
                totalConfidence = totalConfidenceCap;
                adjustConvidenceLevel = true;
                isDecaying = true;
                confidenceUI.updateConfidenceUI(totalConfidence);
            }
            else
            {
                totalConfidence = totalConfidence + confidenceReward;
                adjustConvidenceLevel = true;
                isDecaying = true;
                confidenceUI.updateConfidenceUI(totalConfidence);
            }
        }
        else
        {
            if (!isMaxConfidence)
            {
                totalConfidence = totalConfidenceCap;
                adjustConvidenceLevel = true;
                isDecaying = true;
                confidenceUI.updateConfidenceUI(totalConfidence);
                isMaxConfidence = true;
            }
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
                    adjustConvidenceLevel = true;
                    confidenceUI.updateConfidenceUI(totalConfidence);

                }
                if (totalConfidence <= 0)
                {
                    totalConfidence = 0;
                    isDecaying = false;
                    adjustConvidenceLevel = true;
                    confidenceUI.updateConfidenceUI(totalConfidence);
                }
            }
        }

        if (adjustConvidenceLevel)
        {
            switch (totalConfidence)
            {
                case >= confidenceRequirementFor1 when totalConfidence < confidenceRequirementFor2:
                    timeBetweenShootingConfidence = fireRateLevel1;
                    adjustConvidenceLevel = false;
                    confidenceUI.updateConfidenceUI(totalConfidence);
                    break;
                case >= confidenceRequirementFor2 when totalConfidence < confidenceRequirementFor3:
                    timeBetweenShootingConfidence = fireRateLevel2;
                    adjustConvidenceLevel = false;
                    confidenceUI.updateConfidenceUI(totalConfidence);
                    break;
                case >= confidenceRequirementFor3 when totalConfidence < confidenceRequirementForMAX:
                    timeBetweenShootingConfidence = fireRateLevel3;
                    adjustConvidenceLevel = false;
                    confidenceUI.updateConfidenceUI(totalConfidence);
                    break;
                case >= confidenceRequirementForMAX when totalConfidence < totalConfidenceCap:
                    timeBetweenShootingConfidence = fireRateLevelMAX;
                    adjustConvidenceLevel = false;
                    confidenceUI.updateConfidenceUI(totalConfidence);
                    break;
                case < confidenceRequirementFor1:
                    timeBetweenShootingConfidence = timeBetweenShootingStatic;
                    adjustConvidenceLevel = false;
                    confidenceUI.updateConfidenceUI(totalConfidence);
                    break;
            }
        }
    }

    public void InitializeFireRate(float weaponFireRate)
    {
        Debug.Log(weaponFireRate);
        timeBetweenShootingConfidence = weaponFireRate;
        timeBetweenShootingStatic = weaponFireRate;
        fireRateLevel1 = timeBetweenShootingConfidence - (timeBetweenShootingConfidence) * fireRateIncreaseForConfidenceLevel1;
        fireRateLevel2 = timeBetweenShootingConfidence - (timeBetweenShootingConfidence) * fireRateIncreaseForConfidenceLevel2;
        fireRateLevel3 = timeBetweenShootingConfidence - (timeBetweenShootingConfidence) * fireRateIncreaseForConfidenceLevel3;
        fireRateLevelMAX = timeBetweenShootingConfidence - (timeBetweenShootingConfidence) * fireRateIncreaseForConfidenceLevelMAX;
    }
}
