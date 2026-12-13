using DG.Tweening;
using UnityEngine;
using Utils;

namespace MultimeterTrainingSimulator
{
    public class ProbeComponent : MonoBehaviour, IDragable
    {
        #region Inspector Variables
        [SerializeField] private Vector3 _pickedUpRotation;
        [SerializeField] private float _pickedUpXPosition;
        [Header("Interaction Pin")]
        [SerializeField] private Transform _pinTransform;
        [SerializeField] private float _pinRadius;
        #endregion

        #region Private Variables
        private Vector3 _initialPosition;
        private Vector3 _initialRotation;
        #endregion

        #region Public Variables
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
        private bool TryGetSocket(out ISocket result)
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

                if (collider.TryGetComponent<ISocket>(out ISocket socket))
                {
                    LoggerUtility.LogInEditor("Slot Found!", Color.green);
                    result = socket;
                    return true;
                }
            }

            return false;
        }
        #endregion

        #region Public Methods
        public void OnDropped()
        {
            if (TryGetSocket(out ISocket socket))
            {
                LoggerUtility.LogInEditor("Slot Found!", Color.green);

                transform.DOMove(socket.GetAttachmentPosition(), 0.1f);
                socket.OnFilled();

                return;
            }

            transform.DOMove(_initialPosition, 0.25f);
            transform.DORotate(_initialRotation, 0.25f);
        }

        public void OnPickedUp()
        {
            transform.DORotate(_pickedUpRotation, 0.1f);

            transform.DOMoveX(_pickedUpXPosition, 0.1f);
        }
        #endregion
    }
}
