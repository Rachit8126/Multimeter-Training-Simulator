using UnityEngine;

namespace MultimeterTrainingSimulator
{
    public class SlotComponent : MonoBehaviour, ISocket
    {
        #region Inspector Variables
        [SerializeField] private GameObject _highlightVisualObj;
        [SerializeField] private Transform attachmentTransform;
        #endregion

        #region Private Variables

        #endregion

        #region Public Variables

        #endregion

        #region Monobehaviour Methods

        #endregion

        #region Private Methods

        #endregion

        #region Public Methods
        internal void SetHighlightStatus(bool status)
        {
            _highlightVisualObj.SetActive(status);
        }

        public Vector3 GetAttachmentPosition()
        {
            return attachmentTransform.position;
        }

        public void OnFilled()
        {

        }
        #endregion
    }
}
