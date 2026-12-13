using MultimeterTrainingSimulator.Model;
using UnityEngine;

namespace MultimeterTrainingSimulator
{
    public class SlotComponent : MonoBehaviour
    {
        #region Inspector Variables
        [SerializeField] private GameObject _highlightVisualObj;
        [SerializeField] private Transform attachmentTransform;
        [SerializeField] private SlotType _slotType;
        #endregion

        #region Private Variables

        #endregion

        #region Public Variables
        public SlotType Slottype { get => _slotType; private set => _slotType = value; }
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
