using System.Collections;
using UnityEngine;

public class RewardSequence : MonoBehaviour
{
    [Header("Reward Groups")]
    [SerializeField] private GameObject bottleGrp;
    [SerializeField] private GameObject butterflyGrp;

    [Header("Durations (Seconds)")]
    [SerializeField] private float bottleDuration = 2.5f;
    [SerializeField] private float butterflyDuration = 2.5f;

    private Coroutine sequenceRoutine;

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
    }

    private void OnEnable()
    {
        StartSequence();
    }

    public void StartSequence()
    {
        if (sequenceRoutine != null)
        {
            StopCoroutine(sequenceRoutine);
        }

        sequenceRoutine = StartCoroutine(RunRewardSequence());
    }

    private IEnumerator RunRewardSequence()
    {
        if (bottleGrp != null) bottleGrp.SetActive(true);
        if (butterflyGrp != null) butterflyGrp.SetActive(false);

        yield return new WaitForSeconds(bottleDuration);

        if (bottleGrp != null) bottleGrp.SetActive(false);
        if (butterflyGrp != null) butterflyGrp.SetActive(true);

        yield return new WaitForSeconds(butterflyDuration);

        if (butterflyGrp != null) butterflyGrp.SetActive(false);
        sequenceRoutine = null;
    }
}