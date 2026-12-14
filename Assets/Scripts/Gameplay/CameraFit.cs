using UnityEngine;

namespace LetterPop
{
    /// <summary>Sets the orthographic size so at least minWidth x minHeight world units are always visible.</summary>
    [ExecuteAlways]
    [RequireComponent(typeof(Camera))]
    public class CameraFit : MonoBehaviour
    {
        [SerializeField] float minWidth = 10.8f;
        [SerializeField] float minHeight = 19.2f;

        Camera cam;
        float lastAspect;

        void Awake() => Apply();

        void Update()
        {
            if (cam == null || !Mathf.Approximately(cam.aspect, lastAspect)) Apply();
        }

        void Apply()
        {
            cam = GetComponent<Camera>();
            lastAspect = cam.aspect;
            cam.orthographicSize = Mathf.Max(minHeight * 0.5f, minWidth * 0.5f / cam.aspect);
        }
    }
}
