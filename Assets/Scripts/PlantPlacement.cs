
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlantPlacement : MonoBehaviour
{
    public GameObject plantPrefab;
    public ARRaycastManager raycastManager;

    private GameObject placedPlant;

    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Update()
    {
        if (Touchscreen.current == null)
            return;

        if (Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Vector2 touchPosition =
                Touchscreen.current.primaryTouch.position.ReadValue();

            if (raycastManager.Raycast(
                touchPosition,
                hits,
                TrackableType.PlaneWithinPolygon))
            {
                Pose hitPose = hits[0].pose;

                if (placedPlant == null)
                {
                    placedPlant = Instantiate(
                        plantPrefab,
                        hitPose.position,
                        hitPose.rotation);
                }
                else
                {
                    placedPlant.transform.position = hitPose.position;
                    placedPlant.transform.rotation = hitPose.rotation;
                }
            }
        }
    }
}
