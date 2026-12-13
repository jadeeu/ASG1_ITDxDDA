
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.EventSystems;

public class PlantPlacement : MonoBehaviour
{
    [Header("AR References")]
    public GameObject plantPrefab;
    public ARRaycastManager raycastManager;

    [Header("Plant Care Buttons")]
    public GameObject waterButton;
    public GameObject feedButton;

    private GameObject placedPlant;

    private static List<ARRaycastHit> hits =
        new List<ARRaycastHit>();

    private void Awake()
    {
        // Hide care buttons until the plant is placed
        if (waterButton != null)
            waterButton.SetActive(false);

        if (feedButton != null)
            feedButton.SetActive(false);
    }

    void Update()
    {
        // Don't allow another placement
        if (placedPlant != null)
            return;

        if (Touchscreen.current == null)
            return;

        if (Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            int touchId =
                Touchscreen.current.primaryTouch.touchId.ReadValue();

            // Ignore taps on UI buttons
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
                Pose hitPose = hits[0].pose;

                if (plantPrefab == null)
                {
                    Debug.LogError("Plant Prefab is not assigned!");
                    return;
                }

                placedPlant = Instantiate(
                    plantPrefab,
                    hitPose.position,
                    hitPose.rotation
                );

                // Show care buttons after placement
                if (waterButton != null)
                    waterButton.SetActive(true);

                if (feedButton != null)
                    feedButton.SetActive(true);

                Debug.Log("Plant successfully placed!");
            }
        }
    }
}
