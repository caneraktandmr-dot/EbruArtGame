using UnityEngine;

namespace EbruArtGame.Features
{
    /// <summary>
    /// Single-touch painting and two-finger zoom/rotate controls for mobile and tablet builds.
    /// </summary>
    [DisallowMultipleComponent]
    public class TouchBrushController : MonoBehaviour
    {
        public PaintManager paintManager;
        public Camera mainCamera;
        [Min(0.1f)] public float touchSensitivity = 1f;
        public bool twoFingerRotate = true;

        private float previousPinchDistance;
        private float previousPinchAngle;
        private Vector2 previousTouchPosition;

        private void Awake()
        {
            if (paintManager == null) paintManager = FindObjectOfType<PaintManager>();
            if (mainCamera == null) mainCamera = Camera.main;
        }

        private void Update()
        {
            if (Input.touchCount == 1)
            {
                previousPinchDistance = 0f;
                HandleSingleTouch(Input.GetTouch(0));
            }
            else if (Input.touchCount >= 2)
            {
                HandlePinch(Input.GetTouch(0), Input.GetTouch(1));
            }
            else
            {
                previousPinchDistance = 0f;
            }
        }

        private void HandleSingleTouch(Touch touch)
        {
            if (touch.phase == TouchPhase.Canceled || touch.phase == TouchPhase.Ended) return;
            Vector2 point;
            if (!TryScreenToWater(touch.position, out point)) return;

            if (touch.phase == TouchPhase.Began)
            {
                previousTouchPosition = touch.position;
                if (paintManager != null) paintManager.AddPaint(point, touchSensitivity);
                return;
            }

            if (touch.phase == TouchPhase.Moved && paintManager != null)
            {
                Vector2 delta = (touch.position - previousTouchPosition) * touchSensitivity;
                paintManager.ApplyBrushForce(point, delta, touchSensitivity);
                previousTouchPosition = touch.position;
            }
        }

        private void HandlePinch(Touch first, Touch second)
        {
            float distance = Vector2.Distance(first.position, second.position);
            float angle = Mathf.Atan2(second.position.y - first.position.y, second.position.x - first.position.x) * Mathf.Rad2Deg;
            if (previousPinchDistance <= 0f)
            {
                previousPinchDistance = distance;
                previousPinchAngle = angle;
                return;
            }

            if (mainCamera != null && mainCamera.orthographic && distance > 0.01f)
            {
                mainCamera.orthographicSize = Mathf.Clamp(
                    mainCamera.orthographicSize * previousPinchDistance / distance,
                    1f,
                    30f
                );
                if (twoFingerRotate)
                {
                    float delta = Mathf.DeltaAngle(previousPinchAngle, angle);
                    mainCamera.transform.RotateAround(Vector3.zero, Vector3.up, delta);
                }
            }
            previousPinchDistance = distance;
            previousPinchAngle = angle;
        }

        private bool TryScreenToWater(Vector2 screenPosition, out Vector2 point)
        {
            point = Vector2.zero;
            if (mainCamera == null) return false;
            Ray ray = mainCamera.ScreenPointToRay(screenPosition);
            Plane waterPlane = new Plane(Vector3.up, Vector3.zero);
            float distance;
            if (!waterPlane.Raycast(ray, out distance)) return false;
            Vector3 world = ray.GetPoint(distance);
            point = new Vector2(world.x, world.z);
            return true;
        }
    }
}
