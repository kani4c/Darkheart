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

    private const float CONFIDENCEREQUIREMENTFOR1 = 75f;
    private const float CONFIDENCEREQUIREMENTFOR2 = 150f;
    private const float CONFIDENCEREQUIREMENTFOR3 = 225f;
    private const float CONFIDENCEREQUIREMENTFORMAX = 300f;
    public float fireRateIncreaseForConfidenceLevel1;
    public float fireRateIncreaseForConfidenceLevel2;
    public float fireRateIncreaseForConfidenceLevel3;
    public float fireRateIncreaseForConfidenceLevelMAX;
    private float fireRateLevel1;
    private float fireRateLevel2;
    private float fireRateLevel3;
    private float fireRateLevelMAX;
    public int confidenceLevel = 0; //Public because it needs to be accessed by the playerHealth class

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
                if(totalConfidence <= totalConfidenceCap) //This must be a <= operator or it will break when it hits max confidence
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
                case >= CONFIDENCEREQUIREMENTFOR1 when totalConfidence < CONFIDENCEREQUIREMENTFOR2:
                    timeBetweenShootingConfidence = fireRateLevel1;
                    adjustConvidenceLevel = false;
                    confidenceUI.updateConfidenceUI(totalConfidence);
                    confidenceLevel = 1;
                    break;
                case >= CONFIDENCEREQUIREMENTFOR2 when totalConfidence < CONFIDENCEREQUIREMENTFOR3:
                    timeBetweenShootingConfidence = fireRateLevel2;
                    adjustConvidenceLevel = false;
                    confidenceUI.updateConfidenceUI(totalConfidence);
                    confidenceLevel = 2;
                    break;
                case >= CONFIDENCEREQUIREMENTFOR3 when totalConfidence < CONFIDENCEREQUIREMENTFORMAX:
                    timeBetweenShootingConfidence = fireRateLevel3;
                    adjustConvidenceLevel = false;
                    confidenceUI.updateConfidenceUI(totalConfidence);
                    confidenceLevel = 3;
                    break;
                case >= CONFIDENCEREQUIREMENTFORMAX when totalConfidence < totalConfidenceCap:
                    timeBetweenShootingConfidence = fireRateLevelMAX;
                    adjustConvidenceLevel = false;
                    confidenceUI.updateConfidenceUI(totalConfidence);
                    confidenceLevel = 4;
                    break;
                case < CONFIDENCEREQUIREMENTFOR1:
                    timeBetweenShootingConfidence = timeBetweenShootingStatic;
                    adjustConvidenceLevel = false;
                    confidenceUI.updateConfidenceUI(totalConfidence);
                    confidenceLevel = 0;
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
