using Common;
using MultimeterTrainingSimulator.Model;
using UnityEngine;

namespace MultimeterTrainingSimulator.Controller
{
    public class GameController : EntityController
    {
        #region Inspector Variables
        [SerializeField] private MultimeterController _multimeterController;
        [SerializeField] private MotorController _motorController;
        #endregion Inspector Variables

        #region Public Variables
        #endregion Public Variables

        #region Private Variables
        #endregion Private Variables

        #region Monobehaviour Methods
        private void Start()
        {
            Application.targetFrameRate = 60;

            OnGameStart();
        }
        #endregion Monobehaviour Methods

        #region Private Methods
        #endregion Private Methods

        #region Public Methods
        public override void OnGameStart()
        {
            _multimeterController.SetHubController(this);
            _multimeterController.OnGameStart();

            _motorController.SetHubController(this);
            _motorController.OnGameStart();
        }

        public override void OnGameOver()
        {

        }

        public float GetResistance(SlotType slotType_1, SlotType slotType_2)
        {
            return _motorController.GetResistance((slotType_1, slotType_2));
        }
        #endregion Public Methods
    }
}
