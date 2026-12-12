using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARRewardScanTrigger : MonoBehaviour
{
    [SerializeField] private ARTrackedImageManager trackedImageManager;
    [SerializeField] private GameObject rewardScreenObject;
    [SerializeField] private RewardSequence rewardSequence;
    [SerializeField] private bool triggerOncePerARSession = true;

    private bool hasTriggered;

    private void OnEnable()
    {
        hasTriggered = false;
        if (rewardScreenObject != null) rewardScreenObject.SetActive(false);

        if (trackedImageManager != null)
        {
            trackedImageManager.trackablesChanged.AddListener(OnTrackablesChanged);
        }
    }

    private void OnDisable()
    {
        if (trackedImageManager != null)
        {
            trackedImageManager.trackablesChanged.RemoveListener(OnTrackablesChanged);
        }

        if (rewardScreenObject != null)
        {
            rewardScreenObject.SetActive(false);
        }
    }

    private void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        if (triggerOncePerARSession && hasTriggered) return;

        foreach (ARTrackedImage trackedImage in eventArgs.added)
        {
            if (trackedImage != null && trackedImage.trackingState == TrackingState.Tracking)
            {
                TriggerReward();
                return;
            }
        }

        foreach (ARTrackedImage trackedImage in eventArgs.updated)
        {
            if (trackedImage != null && trackedImage.trackingState == TrackingState.Tracking)
            {
                TriggerReward();
                return;
            }
        }
    }

    [ContextMenu("Simulate Image Scan (Test Reward)")]
    public void TriggerReward()
    {
        hasTriggered = true;

        if (rewardScreenObject != null)
        {
            rewardScreenObject.SetActive(true);
        }

        if (rewardSequence != null)
        {
            rewardSequence.StartSequence();
        }
    }
}