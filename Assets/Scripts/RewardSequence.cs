
using UnityEngine;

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

    private bool rewardsGranted;

    public void StartSequence()
    {
        // Prevent the same scan from granting rewards twice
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

        FirebaseGameManager.Instance.AddWater(waterReward);
        FirebaseGameManager.Instance.AddNectar(nectarReward, true);

        Debug.Log(
            $"Rewards granted: +{waterReward} ml water, " +
            $"+{nectarReward} nectar!"
        );
    }

    public void ResetRewards()
    {
        rewardsGranted = false;
    }
}
