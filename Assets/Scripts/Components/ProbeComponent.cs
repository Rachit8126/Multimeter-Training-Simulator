using DG.Tweening;
using MultimeterTrainingSimulator.Model;
using MultimeterTrainingSimulator.View;
using UnityEngine;
using Utils;

namespace MultimeterTrainingSimulator
{
    public class ProbeComponent : MonoBehaviour, IDragable
    {
        #region Inspector Variables
        [SerializeField] private ProbeType _probeType;
        [SerializeField] private Vector3 _pickedUpRotation;
        [SerializeField] private float _pickedUpXPosition;
        [Header("Interaction Pin")]
        [SerializeField] private Transform _pinTransform;
        [SerializeField] private float _pinRadius;
        #endregion

        #region Private Variables
        private MultimeterView _multimeterView;
        private SlotComponent _connectedSlotComponent;
        private Vector3 _initialPosition;
        private Vector3 _initialRotation;
        #endregion

        #region Public Variables
        public ProbeType Probetype
        {
            get => _probeType; private set => _probeType = value;
        }
        #endregion

        #region Monobehavior Methods
        private void OnDrawGizmos()
        {
            Gizmos.DrawSphere(_pinTransform.position, _pinRadius);
        }

        private void Start()
        {
            _initialPosition = transform.position;
            _initialRotation = transform.eulerAngles;
        }
        #endregion

        #region Private Methods
        private bool TryGetSocket(out SlotComponent result)
        {
            Collider[] collidersArray = new Collider[10];
            int colliderCount = Physics.OverlapSphereNonAlloc(_pinTransform.position, _pinRadius, collidersArray);

            result = null;

            if (colliderCount == 0)
            {
                return false;
            }

            foreach (var collider in collidersArray)
            {
                if (collider == null)
                {
                    continue;
                }

                LoggerUtility.LogInEditor($"Searching Slot! {collider.name}", Color.yellow);

                if (collider.TryGetComponent<SlotComponent>(out SlotComponent slotComponent))
                {
                    if (slotComponent.CurrentProbeComponent)
                    {
                        return false;
                    }

                    LoggerUtility.LogInEditor("Slot Found!", Color.green);
                    result = slotComponent;
                    return true;
                }
            }

            return false;
        }
        #endregion

        #region Public Methods
        public void Initialize(MultimeterView multimeterView)
        {
            _multimeterView = multimeterView;
            _connectedSlotComponent = null;
        }

        public void OnDropped()
        {
            if (TryGetSocket(out SlotComponent slotComponent))
            {
                LoggerUtility.LogInEditor("Slot Found!", Color.green);

                transform.DOMove(slotComponent.GetAttachmentPosition(), 0.1f);
                slotComponent.OnFilled(this);

                _connectedSlotComponent = slotComponent;

                _multimeterView.OnProbeConnected(this, _connectedSlotComponent);

                return;
            }

            transform.DOMove(_initialPosition, 0.25f);
            transform.DORotate(_initialRotation, 0.25f);
        }

        public void OnPickedUp()
        {
            if (_connectedSlotComponent)
            {
                _connectedSlotComponent.SetSlotFree();
                _connectedSlotComponent = null;
                _multimeterView.OnProbeDisconnected(this, _connectedSlotComponent);
            }

            transform.DORotate(_pickedUpRotation, 0.1f);

            transform.DOMoveX(_pickedUpXPosition, 0.1f);
        }
        #endregion
    }
}
