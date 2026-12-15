using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardSequence : MonoBehaviour
{
    [Header("Reward Groups")]
    [SerializeField] private GameObject plantGrp;
    [SerializeField] private GameObject bottleGrp;
    [SerializeField] private GameObject butterflyGrp;

    [Header("Bottle 3D Labels")]
    [SerializeField] private TMP_Text bottleItemText;
    [SerializeField] private TMP_Text bottleValueText;

    [Header("Butterfly 3D Labels")]
    [SerializeField] private TMP_Text butterflyItemText;
    [SerializeField] private TMP_Text butterflyValueText;

    [Header("Reading Task Reward Ranges")]
    [SerializeField] private int readingMinWater = 15;
    [SerializeField] private int readingMaxWater = 30;
    [SerializeField] private int readingMinNectar = 25;
    [SerializeField] private int readingMaxNectar = 38;

    [Header("Exercise Task Reward Ranges")]
    [SerializeField] private int exerciseMinWater = 32;
    [SerializeField] private int exerciseMaxWater = 45;
    [SerializeField] private int exerciseMinNectar = 22;
    [SerializeField] private int exerciseMaxNectar = 34;

    [Header("Default Reward Ranges")]
    [SerializeField] private int defaultMinWater = 20;
    [SerializeField] private int defaultMaxWater = 35;
    [SerializeField] private int defaultMinNectar = 30;
    [SerializeField] private int defaultMaxNectar = 50;

    [Header("Claim & Completion UI")]
    [SerializeField] private GameObject claimButtonObject;
    [SerializeField] private TMP_Text claimButtonText;
    [SerializeField] private TMP_Text rewardFeedbackText;
    [SerializeField] private GameObject rewardsCollectedPanel;
    [SerializeField] private TMP_Text rewardsCollectedText;
    [SerializeField] private GameObject returnButtonObject;
    [SerializeField] private GameObject arBackButtonObject;

    private Button claimButton;
    private Button returnButton;
    private Coroutine sequenceRoutine;
    private bool waterClaimed;
    private bool nectarClaimed;
    private bool isBottleStageActive;
    private bool isButterflyStageActive;
    private int currentWaterReward;
    private int currentNectarReward;

    private void Awake()
    {
        if (plantGrp == null)
        {
            Transform foundPlant = transform.Find("PlantGRP");
            if (foundPlant == null) foundPlant = transform.Find("plantGrp");
            if (foundPlant != null) plantGrp = foundPlant.gameObject;
        }

        if (bottleGrp == null && plantGrp != null)
        {
            Transform foundBottle = plantGrp.transform.Find("bottleGRP");
            if (foundBottle != null) bottleGrp = foundBottle.gameObject;
        }

        if (butterflyGrp == null && plantGrp != null)
        {
            Transform foundButterfly = plantGrp.transform.Find("butterflyGRP");
            if (foundButterfly != null) butterflyGrp = foundButterfly.gameObject;
        }

        if (claimButtonObject != null)
        {
            claimButton = claimButtonObject.GetComponent<Button>();
        }

        if (claimButton != null)
        {
            claimButton.onClick.RemoveListener(OnClaimButtonPressed);
            claimButton.onClick.AddListener(OnClaimButtonPressed);
        }

        if (returnButtonObject != null)
        {
            returnButton = returnButtonObject.GetComponent<Button>();
        }

        if (returnButton != null)
        {
            returnButton.onClick.RemoveListener(OnReturnButtonPressed);
            returnButton.onClick.AddListener(OnReturnButtonPressed);
        }

        SetClaimButtonVisible(false);
        SetRewardsCollectedVisible(false);
        SetArBackButtonVisible(true);
        SetFeedback("");
        ClearRewardLabels();
    }

    private void OnDisable()
    {
        if (sequenceRoutine != null)
        {
            StopCoroutine(sequenceRoutine);
            sequenceRoutine = null;
        }

        if (bottleGrp != null) bottleGrp.SetActive(false);
        if (butterflyGrp != null) butterflyGrp.SetActive(false);
        if (plantGrp != null) plantGrp.SetActive(false);

        isBottleStageActive = false;
        isButterflyStageActive = false;
        SetClaimButtonVisible(false);
        SetRewardsCollectedVisible(false);
        SetArBackButtonVisible(true);
        ClearRewardLabels();
    }

    public void StartSequence()
    {
        if (sequenceRoutine != null)
        {
            StopCoroutine(sequenceRoutine);
        }

        RollTaskRewards();

        waterClaimed = false;
        nectarClaimed = false;
        isBottleStageActive = false;
        isButterflyStageActive = false;

        if (plantGrp != null) plantGrp.SetActive(true);
        SetRewardsCollectedVisible(false);
        SetArBackButtonVisible(true);
        SetFeedback("");
        UpdateRewardLabels();

        sequenceRoutine = StartCoroutine(RunRewardSequence());
    }

    private void RollTaskRewards()
    {
        string currentTask = FirebaseGameManager.Instance != null
            ? FirebaseGameManager.Instance.SelectedTask
            : FirebaseGameManager.NoTaskSelected;

        if (currentTask == "READING")
        {
            currentWaterReward = Random.Range(readingMinWater, readingMaxWater + 1);
            currentNectarReward = Random.Range(readingMinNectar, readingMaxNectar + 1);
        }
        else if (currentTask == "EXERCISE")
        {
            currentWaterReward = Random.Range(exerciseMinWater, exerciseMaxWater + 1);
            currentNectarReward = Random.Range(exerciseMinNectar, exerciseMaxNectar + 1);
        }
        else
        {
            currentWaterReward = Random.Range(defaultMinWater, defaultMaxWater + 1);
            currentNectarReward = Random.Range(defaultMinNectar, defaultMaxNectar + 1);
        }
    }

    private IEnumerator RunRewardSequence()
    {
        if (plantGrp != null) plantGrp.SetActive(true);

        isBottleStageActive = true;
        isButterflyStageActive = false;

        if (bottleGrp != null) bottleGrp.SetActive(true);
        if (butterflyGrp != null) butterflyGrp.SetActive(false);
        SetRewardsCollectedVisible(false);
        SetArBackButtonVisible(true);

        RefreshClaimButtonState();
        yield return new WaitUntil(() => waterClaimed);

        isBottleStageActive = false;
        if (bottleGrp != null) bottleGrp.SetActive(false);

        isButterflyStageActive = true;
        if (butterflyGrp != null) butterflyGrp.SetActive(true);

        RefreshClaimButtonState();
        yield return new WaitUntil(() => nectarClaimed);

        isButterflyStageActive = false;
        if (butterflyGrp != null) butterflyGrp.SetActive(false);
        SetClaimButtonVisible(false);

        if (rewardsCollectedText != null)
        {
            rewardsCollectedText.text = $"Rewards Collected!\n+{currentWaterReward} ml Water  |  +{currentNectarReward} Nectar";
        }
        SetArBackButtonVisible(false);
        SetRewardsCollectedVisible(true);

        sequenceRoutine = null;
    }

    public void OnClaimButtonPressed()
    {
        if (isBottleStageActive && !waterClaimed)
        {
            ClaimWaterReward();
            return;
        }

        if (isButterflyStageActive && !nectarClaimed)
        {
            ClaimNectarReward();
        }
    }

    public void ClaimWaterReward()
    {
        if (waterClaimed) return;

        waterClaimed = true;

        if (FirebaseGameManager.Instance != null)
        {
            FirebaseGameManager.Instance.AddWater(currentWaterReward);
        }

        SetFeedback($"+{currentWaterReward} ml Water Claimed!");
    }

    public void ClaimNectarReward()
    {
        if (nectarClaimed) return;

        nectarClaimed = true;

        if (FirebaseGameManager.Instance != null)
        {
            FirebaseGameManager.Instance.AddNectar(currentNectarReward, true);
        }

        SetFeedback($"+{currentNectarReward} Nectar Claimed!");
    }

    public void OnReturnButtonPressed()
    {
        if (FirebaseGameManager.Instance != null)
        {
            FirebaseGameManager.Instance.ReturnToMainScreenFromAR();
        }
    }

    private void UpdateRewardLabels()
    {
        if (bottleItemText != null)
        {
            bottleItemText.text = "Water";
        }

        if (bottleValueText != null)
        {
            bottleValueText.text = $"+{currentWaterReward} ml";
        }

        if (butterflyItemText != null)
        {
            butterflyItemText.text = "Nectar";
        }

        if (butterflyValueText != null)
        {
            butterflyValueText.text = $"+{currentNectarReward}";
        }
    }

    private void ClearRewardLabels()
    {
        if (bottleItemText != null) bottleItemText.text = "";
        if (bottleValueText != null) bottleValueText.text = "";
        if (butterflyItemText != null) butterflyItemText.text = "";
        if (butterflyValueText != null) butterflyValueText.text = "";
    }

    private void RefreshClaimButtonState()
    {
        if (claimButtonText != null)
        {
            claimButtonText.text = "Claim";
        }

        if (isBottleStageActive)
        {
            SetClaimButtonVisible(!waterClaimed);
            if (claimButton != null) claimButton.interactable = !waterClaimed;
            return;
        }

        if (isButterflyStageActive)
        {
            SetClaimButtonVisible(!nectarClaimed);
            if (claimButton != null) claimButton.interactable = !nectarClaimed;
            return;
        }

        SetClaimButtonVisible(false);
    }

    private void SetClaimButtonVisible(bool visible)
    {
        if (claimButtonObject != null)
        {
            claimButtonObject.SetActive(visible);
        }
    }

    private void SetRewardsCollectedVisible(bool visible)
    {
        if (rewardsCollectedPanel != null)
        {
            rewardsCollectedPanel.SetActive(visible);
        }
    }

    private void SetArBackButtonVisible(bool visible)
    {
        if (arBackButtonObject != null)
        {
            arBackButtonObject.SetActive(visible);
        }
    }

    private void SetFeedback(string message)
    {
        if (rewardFeedbackText != null)
        {
            rewardFeedbackText.text = message;
        }
    }
}