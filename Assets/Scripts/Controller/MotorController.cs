using Common;
using MultimeterTrainingSimulator.Model;

namespace MultimeterTrainingSimulator.Controller
{
    public class MotorController : EntityController
    {
        #region Inspector Variables
        #endregion Inspector Variables

        #region Public Variables
        #endregion Public Variables

        #region Private Variables
        #endregion Private Variables

        #region Monobehaviour Methods
        #endregion Monobehaviour Methods

        #region Private Methods
        #endregion Private Methods

        #region Public Methods
        public override void OnGameStart()
        {

        }

        public override void OnGameOver()
        {

        }

        internal float GetResistance((SlotType slotType_1, SlotType slotType_2) value)
        {
            if (MotorModel.WIRE_PAIR_RESISTANCE_DICT.ContainsKey((value.slotType_1, value.slotType_2)))
            {
                return MotorModel.WIRE_PAIR_RESISTANCE_DICT[(value.slotType_1, value.slotType_2)];
            }

            return 0;
        }
        #endregion Public Methods
    }
}
