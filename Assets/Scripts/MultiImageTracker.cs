using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class MultiImageTracker : MonoBehaviour
{
    private ARTrackedImageManager trackedImageManager;

    [System.Serializable]
    public struct ARModelMapping
    {
        public string imageName;
        public GameObject modelPrefab;
    }

    public List<ARModelMapping> imageToModelMappings;
    private Dictionary<string, GameObject> spawnedPrefabs = new Dictionary<string, GameObject>();

    void Awake()
    {
        trackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        trackedImageManager.trackablesChanged.AddListener(OnTrackedImagesChanged);
    }

    void OnDisable()
    {
        trackedImageManager.trackablesChanged.RemoveListener(OnTrackedImagesChanged);
    }

    void OnTrackedImagesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (var trackedImage in eventArgs.added)
        {
            string imageName = trackedImage.referenceImage.name;

            foreach (var mapping in imageToModelMappings)
            {
                if (mapping.imageName == imageName && !spawnedPrefabs.ContainsKey(imageName))
                {
                    GameObject newModel = Instantiate(mapping.modelPrefab, trackedImage.transform);
                    newModel.transform.localPosition = Vector3.zero;
                    newModel.transform.localRotation = Quaternion.identity;
                    spawnedPrefabs.Add(imageName, newModel);
                }
            }
        }

        foreach (var trackedImage in eventArgs.updated)
        {
            string imageName = trackedImage.referenceImage.name;
            if (spawnedPrefabs.TryGetValue(imageName, out GameObject spawnedModel))
            {
                if (trackedImage.trackingState == UnityEngine.XR.ARSubsystems.TrackingState.Tracking)
                {
                    spawnedModel.SetActive(true);
                    // Update position, but allow local script to control Y rotation and scaling
                    spawnedModel.transform.position = trackedImage.transform.position;
                }
                else
                {
                    spawnedModel.SetActive(false);
                }
            }
        }
    }
}
