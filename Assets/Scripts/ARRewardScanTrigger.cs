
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

    [Header("Plant Care")]
    [SerializeField] private GameObject plantCarePanel;

    [Header("Scan Feedback")]
    [SerializeField] private TMP_Text scanFeedbackText;

    [Header("Reference Image Names")]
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
            scanFeedbackText.text = "";

        if (trackedImageManager != null)
        {
            trackedImageManager.trackablesChanged.AddListener(
                OnTrackablesChanged
            );
        }
        else
        {
            Debug.LogError("ARTrackedImageManager not assigned!");
        }
    }

    private void OnDisable()
    {
        if (trackedImageManager != null)
        {
            trackedImageManager.trackablesChanged.RemoveListener(
                OnTrackablesChanged
            );
        }
    }

    private void OnTrackablesChanged(
        ARTrackablesChangedEventArgs<ARTrackedImage> changes)
    {
        foreach (ARTrackedImage image in changes.added)
        {
            CheckScannedImage(image);
        }

        foreach (ARTrackedImage image in changes.updated)
        {
            CheckScannedImage(image);
        }
    }

    private void CheckScannedImage(ARTrackedImage trackedImage)
    {
        if (hasTriggered)
            return;

        if (trackedImage.trackingState != TrackingState.Tracking)
            return;

        string scannedImageName =
            trackedImage.referenceImage.name;

        string selectedTask =
            FirebaseGameManager.Instance.SelectedTask;

        if (selectedTask == "READING" &&
            scannedImageName == bookImageName)
        {
            TriggerReward();
        }
        else if (selectedTask == "EXERCISE" &&
                 scannedImageName == shoesImageName)
        {
            TriggerReward();
        }
        else
        {
            if (scanFeedbackText != null)
            {
                scanFeedbackText.text =
                    "Wrong item! Please scan the correct picture.";
            }
        }
    }

    private void TriggerReward()
    {
        if (hasTriggered)
            return;

        hasTriggered = true;

        if (scanFeedbackText != null)
            scanFeedbackText.text = "";

        if (plantCarePanel != null)
            plantCarePanel.SetActive(false);

        if (plantPlacement != null)
            plantPlacement.enabled = false;

        if (rewardSequence != null)
        {
            rewardSequence.StartSequence();
        }
        else
        {
            Debug.LogError("RewardSequence not assigned!");
        }
    }
}
