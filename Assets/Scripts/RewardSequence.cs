
using UnityEngine;
using TMPro;

public class RewardSequence : MonoBehaviour
{
    [Header("Reading Task Rewards")]
    [SerializeField] private int readingMinWater = 15;
    [SerializeField] private int readingMaxWater = 30;
    [SerializeField] private int readingMinNectar = 25;
    [SerializeField] private int readingMaxNectar = 38;

    [Header("Exercise Task Rewards")]
    [SerializeField] private int exerciseMinWater = 32;
    [SerializeField] private int exerciseMaxWater = 45;
    [SerializeField] private int exerciseMinNectar = 22;
    [SerializeField] private int exerciseMaxNectar = 34;

    [Header("Reward Screen UI")]
    [SerializeField] private GameObject rewardScreenObject;
    [SerializeField] private TMP_Text waterRewardText;
    [SerializeField] private TMP_Text nectarRewardText;
    [SerializeField] private GameObject plantCarePanel;

    private bool rewardsGranted;

    public void StartSequence()
    {
        if (rewardsGranted)
            return;

        if (FirebaseGameManager.Instance == null)
        {
            Debug.LogError("FirebaseGameManager not found!");
            return;
        }

        string currentTask =
            FirebaseGameManager.Instance.SelectedTask;

        int waterReward;
        int nectarReward;

        if (currentTask == "READING")
        {
            waterReward = Random.Range(
                readingMinWater, readingMaxWater + 1);

            nectarReward = Random.Range(
                readingMinNectar, readingMaxNectar + 1);
        }
        else if (currentTask == "EXERCISE")
        {
            waterReward = Random.Range(
                exerciseMinWater, exerciseMaxWater + 1);

            nectarReward = Random.Range(
                exerciseMinNectar, exerciseMaxNectar + 1);
        }
        else
        {
            Debug.LogWarning("No valid task selected!");
            return;
        }

        rewardsGranted = true;

        // Give rewards through Firebase.
        FirebaseGameManager.Instance.AddWater(waterReward);
        FirebaseGameManager.Instance.AddNectar(nectarReward, true);

        // Display actual reward amounts.
        if (waterRewardText != null)
            waterRewardText.text = "+" + waterReward + " Water";

        if (nectarRewardText != null)
            nectarRewardText.text = "+" + nectarReward + " Nectar";

        // Keep Plant Care hidden until Claim is pressed.
        if (plantCarePanel != null)
            plantCarePanel.SetActive(false);

        // Show Reward Screen.
        if (rewardScreenObject != null)
            rewardScreenObject.SetActive(true);

        Debug.Log(
            $"Rewards granted: +{waterReward} ml water, " +
            $"+{nectarReward} nectar!"
        );
    }

    public void ContinueToPlantCare()
    {
        // Hide Reward Screen.
        if (rewardScreenObject != null)
            rewardScreenObject.SetActive(false);

        // Show Plant Care.
        if (plantCarePanel != null)
            plantCarePanel.SetActive(true);

        // Enable plant placement.
        PlantPlacement placement =
            FindAnyObjectByType<PlantPlacement>();

        if (placement != null)
        {
            placement.enabled = true;
        }
        else
        {
            Debug.LogError("PlantPlacement not found!");
        }
    }
}
