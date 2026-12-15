
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.EventSystems;
using TMPro;

public class PlantPlacement : MonoBehaviour
{
    [Header("AR References")]
    public GameObject plantPrefab;
    public ARRaycastManager raycastManager;

    [Header("Plant Care Buttons")]
    public GameObject waterButton;
    public GameObject feedButton;

    [Header("Plant Effects")]
    public float effectDuration = 2f;
    public int waterCost = 5;
    public int nectarCost = 5;

    [Header("Feedback Text")]
    public TMP_Text feedbackText;

    private GameObject placedPlant;
    private GameObject bottleEffect;
    private GameObject butterflyEffect;

    private Coroutine effectCoroutine;

    private static List<ARRaycastHit> hits =
        new List<ARRaycastHit>();

    private void Awake()
    {
        if (waterButton != null)
            waterButton.SetActive(false);

        if (feedButton != null)
            feedButton.SetActive(false);
    }

    private void Update()
    {
        if (placedPlant != null)
            return;

        if (Touchscreen.current == null)
            return;

        if (Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            int touchId =
                Touchscreen.current.primaryTouch.touchId.ReadValue();

            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject(touchId))
                return;

            Vector2 touchPosition =
                Touchscreen.current.primaryTouch.position.ReadValue();

            if (raycastManager != null &&
                raycastManager.Raycast(
                    touchPosition,
                    hits,
                    TrackableType.PlaneWithinPolygon))
            {
                if (plantPrefab == null)
                {
                    Debug.LogError("Plant Prefab is not assigned!");
                    return;
                }

                Pose hitPose = hits[0].pose;

                placedPlant = Instantiate(
                    plantPrefab,
                    hitPose.position,
                    hitPose.rotation
                );

                Transform bottleTransform = FindChild(
                    placedPlant.transform,
                    "bottleGRP"
                );

                Transform butterflyTransform = FindChild(
                    placedPlant.transform,
                    "butterflyGRP"
                );

                bottleEffect = bottleTransform != null
                    ? bottleTransform.gameObject
                    : null;

                butterflyEffect = butterflyTransform != null
                    ? butterflyTransform.gameObject
                    : null;

                if (bottleEffect != null)
                    bottleEffect.SetActive(false);

                if (butterflyEffect != null)
                    butterflyEffect.SetActive(false);

                if (waterButton != null)
                    waterButton.SetActive(true);

                if (feedButton != null)
                    feedButton.SetActive(true);

                Debug.Log("Plant successfully placed!");
            }
        }
    }

    private Transform FindChild(
        Transform parent,
        string childName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == childName)
                return child;

            Transform result = FindChild(child, childName);

            if (result != null)
                return result;
        }

        return null;
    }

    public void WaterPlant()
    {
        if (placedPlant == null)
            return;

        if (FirebaseGameManager.Instance == null)
            return;

        if (!FirebaseGameManager.Instance.SpendWater(waterCost))
        {
            ShowFeedback("Not enough water!");
            return;
        }

        ShowEffect(bottleEffect);
        ShowFeedback("Watering your plant!");
    }

    public void FeedPlant()
    {
        if (placedPlant == null)
            return;

        if (FirebaseGameManager.Instance == null)
            return;

        if (!FirebaseGameManager.Instance.SpendNectar(nectarCost))
        {
            ShowFeedback("Not enough nectar!");
            return;
        }

        ShowEffect(butterflyEffect);
        ShowFeedback("Feeding your plant!");
    }

    private void ShowEffect(GameObject effect)
    {
        if (effect == null)
        {
            Debug.LogWarning("Plant effect was not found!");
            return;
        }

        if (effectCoroutine != null)
            StopCoroutine(effectCoroutine);

        effectCoroutine = StartCoroutine(
            ShowEffectRoutine(effect)
        );
    }

    private IEnumerator ShowEffectRoutine(GameObject effect)
    {
        if (bottleEffect != null)
            bottleEffect.SetActive(false);

        if (butterflyEffect != null)
            butterflyEffect.SetActive(false);

        effect.SetActive(true);

        yield return new WaitForSeconds(effectDuration);

        effect.SetActive(false);
        effectCoroutine = null;
    }

    private void ShowFeedback(string message)
    {
        if (feedbackText != null)
        {
            feedbackText.gameObject.SetActive(true);
            feedbackText.text = message;
        }

        Debug.Log(message);
    }
}
