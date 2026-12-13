
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;

public class ARRewardScanTrigger : MonoBehaviour
{
    [Header("AR References")]
    [SerializeField] private ARTrackedImageManager trackedImageManager;

    [Header("Reward References")]
    [SerializeField] private GameObject rewardScreenObject;
    [SerializeField] private RewardSequence rewardSequence;

    [Header("Scan Feedback")]
    [SerializeField] private TMP_Text scanFeedbackText;

    [Header("Image Names")]
    [SerializeField] private string shoesImageName =
        "photo_2026-12-07_21-42-36";

    [SerializeField] private string bookImageName =
        "photo_2026-12-08_02-21-14";

    [Header("Settings")]
    [SerializeField] private bool triggerOncePerARSession = true;

    private bool hasTriggered;

    private void OnEnable()
    {
        hasTriggered = false;

        if (rewardScreenObject != null)
            rewardScreenObject.SetActive(false);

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

        if (rewardScreenObject != null)
            rewardScreenObject.SetActive(false);
    }

    private void OnTrackablesChanged(
        ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        if (triggerOncePerARSession && hasTriggered)
            return;

        foreach (ARTrackedImage trackedImage in args.added)
            CheckScannedImage(trackedImage);

        foreach (ARTrackedImage trackedImage in args.updated)
            CheckScannedImage(trackedImage);
    }

    private void CheckScannedImage(ARTrackedImage trackedImage)
    {
        if (triggerOncePerARSession && hasTriggered)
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
        hasTriggered = true;

        ShowScanFeedback("");

        if (rewardScreenObject != null)
            rewardScreenObject.SetActive(true);

        if (rewardSequence != null)
            rewardSequence.StartSequence();
    }

    private void ShowScanFeedback(string message)
    {
        if (scanFeedbackText != null)
            scanFeedbackText.text = message;
    }
}
