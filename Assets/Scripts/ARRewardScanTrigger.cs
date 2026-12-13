
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;

public class ARRewardScanTrigger : MonoBehaviour
{
    [Header("AR References")]
    [SerializeField] private ARTrackedImageManager trackedImageManager;
    [SerializeField] private PlantPlacement plantPlacement;

    [Header("Reward References")]
    [SerializeField] private RewardSequence rewardSequence;
    [SerializeField] private GameObject rewardScreenObject;

    [Header("Plant Care UI")]
    [SerializeField] private GameObject plantCarePanel;

    [Header("Scan Feedback")]
    [SerializeField] private TMP_Text scanFeedbackText;

    [Header("Image Names")]
    [SerializeField] private string shoesImageName =
        "photo_2026-12-07_21-42-36";

    [SerializeField] private string bookImageName =
        "photo_2026-12-08_02-21-14";

    private bool hasTriggered;

    private void OnEnable()
    {
        hasTriggered = false;

        if (plantCarePanel != null)
            plantCarePanel.SetActive(false);

        if (rewardScreenObject != null)
            rewardScreenObject.SetActive(false);

        if (plantPlacement != null)
            plantPlacement.enabled = false;

        if (scanFeedbackText != null)
        {
            scanFeedbackText.gameObject.SetActive(true);
            scanFeedbackText.text = "";
        }

        if (trackedImageManager != null)
        {
            trackedImageManager.trackablesChanged.AddListener(
                OnTrackablesChanged);
        }
    }

    private void OnDisable()
    {
        if (trackedImageManager != null)
        {
            trackedImageManager.trackablesChanged.RemoveListener(
                OnTrackablesChanged);
        }
    }

    private void OnTrackablesChanged(
        ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        if (hasTriggered)
            return;

        foreach (ARTrackedImage trackedImage in args.added)
            CheckScannedImage(trackedImage);

        foreach (ARTrackedImage trackedImage in args.updated)
            CheckScannedImage(trackedImage);
    }

    private void CheckScannedImage(ARTrackedImage trackedImage)
    {
        if (hasTriggered)
            return;

        if (trackedImage.trackingState != TrackingState.Tracking)
            return;

        string scannedImage = trackedImage.referenceImage.name;

        string selectedTask = FirebaseGameManager.Instance != null
            ? FirebaseGameManager.Instance.SelectedTask
            : "NONE";

        bool correctImage =
            (selectedTask == "EXERCISE" &&
             scannedImage == shoesImageName) ||
            (selectedTask == "READING" &&
             scannedImage == bookImageName);

        if (correctImage)
        {
            TriggerReward();
        }
        else
        {
            string message = selectedTask == "EXERCISE"
                ? "Please scan your running shoes!"
                : selectedTask == "READING"
                    ? "Please scan your book!"
                    : "Please select a task first!";

            ShowScanFeedback(message);
        }
    }

    public void TriggerReward()
    {
        if (hasTriggered)
            return;

        hasTriggered = true;

        ShowScanFeedback("");

        // Automatically grant rewards
        if (rewardSequence != null)
        {
            rewardSequence.StartSequence();
        }
        else
        {
            Debug.LogError("RewardSequence is not assigned!");
        }

        // Hide old reward screen
        if (rewardScreenObject != null)
            rewardScreenObject.SetActive(false);

        // Hide scanning feedback
        if (scanFeedbackText != null)
            scanFeedbackText.gameObject.SetActive(false);

        // Show Plant Care UI
        if (plantCarePanel != null)
            plantCarePanel.SetActive(true);

        // Enable plant placement
        if (plantPlacement != null)
            plantPlacement.enabled = true;
    }

    private void ShowScanFeedback(string message)
    {
        if (scanFeedbackText != null)
        {
            scanFeedbackText.gameObject.SetActive(true);
            scanFeedbackText.text = message;
        }
    }
}
