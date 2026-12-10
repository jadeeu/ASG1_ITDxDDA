using System.Collections;
using UnityEngine;

public class RewardSequence : MonoBehaviour
{
    [SerializeField] private GameObject waterGroup;
    [SerializeField] private GameObject sunGroup;
    [SerializeField] private float waterDuration = 2.5f;

    private Coroutine sequenceRoutine;

    void OnEnable()
    {
        StartSequence();
    }

    public void StartSequence()
    {
        if (sequenceRoutine != null)
        {
            StopCoroutine(sequenceRoutine);
        }

        if (waterGroup != null) waterGroup.SetActive(true);
        if (sunGroup != null) sunGroup.SetActive(false);

        sequenceRoutine = StartCoroutine(SwitchToSunAfterDelay());
    }

    private IEnumerator SwitchToSunAfterDelay()
    {
        yield return new WaitForSeconds(waterDuration);

        if (waterGroup != null) waterGroup.SetActive(false);
        if (sunGroup != null) sunGroup.SetActive(true);
    }
}