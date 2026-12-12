using UnityEngine;

namespace MultimeterTrainingSimulator
{
    public class ProbeComponent : MonoBehaviour, IDragable
    {
        #region Inspector Variables
        [SerializeField] private Vector3 _pickedUpRotation;
        #endregion

        #region Private Variables
        private Vector3 _initialPosition;
        private Vector3 _initialRotation;
        #endregion

        #region Public Variables
        #endregion

        #region Monobehavior Methods
        private void Start()
        {
            _initialPosition = transform.position;
            _initialRotation = transform.eulerAngles;
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public void OnDropped()
        {
            transform.position = _initialPosition;
            transform.eulerAngles = _initialRotation;
        }

        public void OnPickedUp()
        {
            transform.eulerAngles = _pickedUpRotation;
        }
        #endregion
    }
}
