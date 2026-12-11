using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardSequence : MonoBehaviour
{
    [Header("Reward Groups")]
    [SerializeField] private GameObject bottleGrp;
    [SerializeField] private GameObject butterflyGrp;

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
    [SerializeField] private int defaultMinWater = 0;
    [SerializeField] private int defaultMaxWater = 0;
    [SerializeField] private int defaultMinNectar = 0;
    [SerializeField] private int defaultMaxNectar = 0;

    [Header("Claim UI")]
    [SerializeField] private GameObject claimButtonObject;
    [SerializeField] private Button claimButton;
    [SerializeField] private TMP_Text claimButtonText;
    [SerializeField] private TMP_Text rewardFeedbackText;

    private Coroutine sequenceRoutine;
    private bool waterClaimed;
    private bool nectarClaimed;
    private bool isBottleStageActive;
    private bool isButterflyStageActive;
    private int currentWaterReward;
    private int currentNectarReward;

    private void Awake()
    {
        if (bottleGrp == null)
        {
            Transform foundBottle = transform.Find("bottleGRP");
            if (foundBottle != null) bottleGrp = foundBottle.gameObject;
        }

        if (butterflyGrp == null)
        {
            Transform foundButterfly = transform.Find("butterflyGRP");
            if (foundButterfly != null) butterflyGrp = foundButterfly.gameObject;
        }

        if (claimButton == null && claimButtonObject != null)
        {
            claimButton = claimButtonObject.GetComponent<Button>();
        }

        if (claimButton != null)
        {
            claimButton.onClick.RemoveListener(OnClaimButtonPressed);
            claimButton.onClick.AddListener(OnClaimButtonPressed);
        }

        SetClaimButtonVisible(false);
        SetFeedback("");
    }

    private void OnEnable()
    {
        StartSequence();
    }

    private void OnDisable()
    {
        if (sequenceRoutine != null)
        {
            StopCoroutine(sequenceRoutine);
            sequenceRoutine = null;
        }

        isBottleStageActive = false;
        isButterflyStageActive = false;
        SetClaimButtonVisible(false);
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
        SetFeedback("");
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
        isBottleStageActive = true;
        isButterflyStageActive = false;

        if (bottleGrp != null) bottleGrp.SetActive(true);
        if (butterflyGrp != null) butterflyGrp.SetActive(false);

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

        RefreshClaimButtonState();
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
        RefreshClaimButtonState();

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
        RefreshClaimButtonState();

        if (FirebaseGameManager.Instance != null)
        {
            FirebaseGameManager.Instance.AddNectar(currentNectarReward, true);
        }

        SetFeedback($"+{currentNectarReward} Nectar Claimed!");
    }

    private void RefreshClaimButtonState()
    {
        if (isBottleStageActive)
        {
            SetClaimButtonVisible(!waterClaimed);
            if (claimButtonText != null) claimButtonText.text = $"Claim +{currentWaterReward} ml";
            if (claimButton != null) claimButton.interactable = !waterClaimed;
            return;
        }

        if (isButterflyStageActive)
        {
            SetClaimButtonVisible(!nectarClaimed);
            if (claimButtonText != null) claimButtonText.text = $"Claim +{currentNectarReward} Nectar";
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
        else if (claimButton != null)
        {
            claimButton.gameObject.SetActive(visible);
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