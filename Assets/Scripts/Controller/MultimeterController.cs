using Common;
using MultimeterTrainingSimulator.View;

namespace MultimeterTrainingSimulator.Controller
{
    public class MultimeterController : EntityController
    {
        #region Inspector Variables
        #endregion Inspector Variables

        #region Public Variables
        #endregion Public Variables

        #region Private Variables
        private SlotComponent _redSlotComponent;
        private SlotComponent _blackSlotComponent;
        #endregion Private Variables

        #region Monobehaviour Methods
        #endregion Monobehaviour Methods

        #region Private Methods
        #endregion Private Methods

        #region Public Methods
        public override void OnGameStart()
        {
            view.SetController(this);
            view.OnGameStart();
        }

        public override void OnGameOver()
        {

        }

        internal void OnProbeConnected(ProbeComponent probeComponent, SlotComponent slotComponent)
        {
            if (probeComponent.Probetype == Model.ProbeType.RED)
            {
                _redSlotComponent = slotComponent;
            }

            if (probeComponent.Probetype == Model.ProbeType.BLACK)
            {
                _blackSlotComponent = slotComponent;
            }

            if (_redSlotComponent && _blackSlotComponent)
            {
                float resistance = GetGameController<GameController>().GetResistance(_redSlotComponent.Slottype, _blackSlotComponent.Slottype);

                GetView<MultimeterView>().SetMultimeterReading(resistance);

                if (resistance != 0)
                {
                    AudioManager.Instance.PlaySfx(SfxType.BEEP);
                    GetGameController<GameController>().AddReading(_redSlotComponent.Slottype, _blackSlotComponent.Slottype, resistance);
                }
            }
        }

        internal void OnProbeDisconnected(ProbeComponent probeComponent, SlotComponent _)
        {
            if (probeComponent.Probetype == Model.ProbeType.RED)
            {
                _redSlotComponent = null;
            }

            if (probeComponent.Probetype == Model.ProbeType.BLACK)
            {
                _blackSlotComponent = null;
            }

            GetView<MultimeterView>().SetMultimeterReading(0);
        }
        #endregion Public Methods
    }
}
