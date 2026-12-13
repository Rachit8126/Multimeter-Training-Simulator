using Common;
using MultimeterTrainingSimulator.Controller;
using TMPro;
using UnityEngine;

namespace MultimeterTrainingSimulator.View
{
    public class MultimeterView : EntityView
    {
        #region Inspector Variables
        [SerializeField] private ProbeComponent _redProbeComponent;
        [SerializeField] private ProbeComponent _blackProbeComponent;
        [SerializeField] private TextMeshProUGUI _multimeterReadingText;
        #endregion Inspector Variables

        #region Public Variables
        #endregion Public Variables

        #region Private Variables
        #endregion Private Variables

        #region Private Methods
        #endregion Private Methods

        #region Public Methods
        public override void OnGameStart()
        {
            _redProbeComponent.Initialize(this);
            _blackProbeComponent.Initialize(this);

            SetMultimeterReading(0);
        }

        public override void OnGameOver()
        {

        }

        internal void OnProbeConnected(ProbeComponent probeComponent, SlotComponent connectedSlotComponent)
        {
            GetController<MultimeterController>().OnProbeConnected(probeComponent, connectedSlotComponent);
        }

        internal void OnProbeDisconnected(ProbeComponent probeComponent, SlotComponent connectedSlotComponent)
        {
            GetController<MultimeterController>().OnProbeDisconnected(probeComponent, connectedSlotComponent);
        }

        internal void SetMultimeterReading(float value)
        {
            _multimeterReadingText.text = value.ToString("0000");
        }
        #endregion Public Methods
    }
}
