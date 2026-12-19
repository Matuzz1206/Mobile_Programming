using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFitWidth : MonoBehaviour
{
    public float targetWidth = 10f; 

    void Start() { Fit(); }

    void Fit()
    {
        Camera cam = GetComponent<Camera>();
        cam.orthographicSize = targetWidth / (2f * cam.aspect);
    }
}