using UnityEngine;
using UnityEngine.InputSystem;

namespace MultimeterTrainingSimulator.Managers
{
    /// <summary>
    /// Picks up an IDragable under the finger or mouse and moves it while the press is held.
    /// Only one object can be dragged at a time.
    /// </summary>
    public class InputTouchManager : MonoBehaviour
    {
        #region Inspector Variables
        [Header("Raycast")]
        [SerializeField] private Camera _raycastCamera;
        [SerializeField] private LayerMask _draggableLayers = ~0;
        [SerializeField, Min(0f)] private float _maxRayDistance = 100f;

        [Header("Drag Axes (World Space)")]
        [SerializeField] private bool _followX = true;
        [SerializeField] private bool _followY;
        [SerializeField] private bool _followZ = true;

        [Header("Movement")]
        [Tooltip("How quickly the object catches up with the pointer. 0 moves it instantly.")]
        [SerializeField, Min(0f)] private float _followSpeed = 25f;
        #endregion Inspector Variables

        #region Private Variables
        private IDragable _heldDragable;
        private Transform _heldTransform;
        private Plane _dragPlane;
        private Vector3 _grabOffset;
        private Vector3 _targetPosition;
        #endregion Private Variables

        #region Monobehaviour Methods
        private void Awake()
        {
            if (_raycastCamera == null)
            {
                _raycastCamera = Camera.main;
            }
        }

        private void Update()
        {
            bool isPressed = TryReadPointer(out Vector2 screenPosition, out bool pressedThisFrame);

            if (_heldDragable == null)
            {
                if (pressedThisFrame)
                {
                    TryPickUp(screenPosition);
                }

                return;
            }

            // The held object can be destroyed by another script mid-drag.
            if (_heldTransform == null)
            {
                ClearHeld();
                return;
            }

            if (!isPressed)
            {
                Drop();
                return;
            }

            Drag(screenPosition);
        }

        private void OnDisable()
        {
            if (_heldDragable != null)
            {
                Drop();
            }
        }
        #endregion Monobehaviour Methods

        #region Private Methods
        /// <summary>
        /// Reads the primary touch, or the left mouse button when the screen is not being touched.
        /// Returns true while the press is held.
        /// </summary>
        private bool TryReadPointer(out Vector2 screenPosition, out bool pressedThisFrame)
        {
            Touchscreen touchscreen = Touchscreen.current;

            if (touchscreen != null)
            {
                var touch = touchscreen.primaryTouch;

                if (touch.press.isPressed || touch.press.wasPressedThisFrame)
                {
                    screenPosition = touch.position.ReadValue();
                    pressedThisFrame = touch.press.wasPressedThisFrame;
                    return touch.press.isPressed;
                }
            }

            Mouse mouse = Mouse.current;

            if (mouse != null)
            {
                screenPosition = mouse.position.ReadValue();
                pressedThisFrame = mouse.leftButton.wasPressedThisFrame;
                return mouse.leftButton.isPressed;
            }

            screenPosition = default;
            pressedThisFrame = false;
            return false;
        }

        private void TryPickUp(Vector2 screenPosition)
        {
            if (_raycastCamera == null || !(_followX || _followY || _followZ))
            {
                return;
            }

            Ray ray = _raycastCamera.ScreenPointToRay(screenPosition);

            if (!Physics.Raycast(ray, out RaycastHit hit, _maxRayDistance, _draggableLayers))
            {
                return;
            }

            IDragable dragable = hit.collider.GetComponentInParent<IDragable>();

            if (dragable is not Component component)
            {
                return;
            }

            _dragPlane = CreateDragPlane(hit.point);

            if (!_dragPlane.Raycast(ray, out float distance))
            {
                return;
            }

            _heldDragable = dragable;
            _heldTransform = component.transform;

            // Keeps the object from jumping so that its pivot sits under the pointer.
            _grabOffset = _heldTransform.position - ray.GetPoint(distance);
            _targetPosition = _heldTransform.position;

            _heldDragable.OnPickedUp();
        }

        private Plane CreateDragPlane(Vector3 point)
        {
            // With two axes enabled, drag on the plane they form.
            if (_followX && _followY && !_followZ) return new Plane(Vector3.forward, point);
            if (_followX && _followZ && !_followY) return new Plane(Vector3.up, point);
            if (_followY && _followZ && !_followX) return new Plane(Vector3.right, point);

            // With one or three axes, drag on a plane facing the camera.
            return new Plane(-_raycastCamera.transform.forward, point);
        }

        private void Drag(Vector2 screenPosition)
        {
            Ray ray = _raycastCamera.ScreenPointToRay(screenPosition);
            Vector3 currentPosition = _heldTransform.position;

            // The ray misses when it runs parallel to or away from the plane. Keep the last target.
            if (_dragPlane.Raycast(ray, out float distance))
            {
                Vector3 pointerPosition = ray.GetPoint(distance) + _grabOffset;

                _targetPosition.x = _followX ? pointerPosition.x : currentPosition.x;
                _targetPosition.y = _followY ? pointerPosition.y : currentPosition.y;
                _targetPosition.z = _followZ ? pointerPosition.z : currentPosition.z;
            }

            _heldTransform.position = _followSpeed > 0f
                ? Vector3.Lerp(currentPosition, _targetPosition, 1f - Mathf.Exp(-_followSpeed * Time.deltaTime))
                : _targetPosition;
        }

        private void Drop()
        {
            IDragable dragable = _heldDragable;
            bool stillExists = _heldTransform != null;

            if (stillExists)
            {
                // Finish the smoothing so the object lands where it was released.
                _heldTransform.position = _targetPosition;
            }

            ClearHeld();

            if (stillExists)
            {
                dragable.OnDropped();
            }
        }

        private void ClearHeld()
        {
            _heldDragable = null;
            _heldTransform = null;
        }
        #endregion Private Methods
    }
}
