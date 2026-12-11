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
            trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
        }
    }

    private void OnDisable()
    {
        if (trackedImageManager != null)
        {
            trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
        }

        if (rewardScreenObject != null)
        {
            rewardScreenObject.SetActive(false);
        }
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        if (triggerOncePerARSession && hasTriggered) return;

        foreach (ARTrackedImage trackedImage in args.added)
        {
            if (trackedImage.trackingState == TrackingState.Tracking)
            {
                TriggerReward();
                return;
            }
        }

        foreach (ARTrackedImage trackedImage in args.updated)
        {
            if (trackedImage.trackingState == TrackingState.Tracking)
            {
                TriggerReward();
                return;
            }
        }
    }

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