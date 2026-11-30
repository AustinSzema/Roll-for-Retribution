using System.Collections;
using UnityEngine;

public class CameraAutoScale : MonoBehaviour
{
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = FindObjectOfType<Camera>(); // this is dumb
        CheckVisibility();
    }

    public void CheckVisibility()
    {
        
        // Get all objects with Renderer in the scene
        Renderer[] renderers = FindObjectsOfType<Renderer>();
        
        if (renderers.Length == 0)
            return;

        // Calculate the combined bounds of all renderers
        Bounds bounds = new Bounds(renderers[0].bounds.center, Vector3.zero);
        foreach (Renderer renderer in renderers)
        {
            bounds.Encapsulate(renderer.bounds);
        }

        // Adjust the camera to fit the bounds
        ScaleCamera(bounds);
    }

    private void ScaleCamera(Bounds bounds)
    {
        float vertExtent = bounds.size.y / 2f;
        float horzExtent = bounds.size.x / 2f;

        // Calculate the orthographic size needed to fit the bounds vertically
        float requiredOrthographicSize = vertExtent;
        
        // Calculate the orthographic size needed to fit the bounds horizontally
        // considering the aspect ratio of the camera
        float screenAspect = (float)Screen.width / (float)Screen.height;
        float requiredHorizontalOrthographicSize = horzExtent / screenAspect;

        if (mainCamera == null)
        {
            mainCamera = FindObjectOfType<Camera>(); // this is dumb
        }
        // Set the camera's orthographic size to the larger of the two sizes
        mainCamera.orthographicSize = Mathf.Max(requiredOrthographicSize, requiredHorizontalOrthographicSize);

        // Adjust the camera position to center the bounds
        mainCamera.transform.position = new Vector3(bounds.center.x, bounds.center.y, mainCamera.transform.position.z);
    }
}