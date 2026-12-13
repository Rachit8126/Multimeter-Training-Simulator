using Common;
using MultimeterTrainingSimulator.Model;
using MultimeterTrainingSimulator.View;
using System.Collections.Generic;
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
        private List<(SlotType, SlotType)> _calculatedSlotList;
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
            _calculatedSlotList = new();

            view.SetController(this);
            view.OnGameStart();

            _multimeterController.SetHubController(this);
            _multimeterController.OnGameStart();

            _motorController.SetHubController(this);
            _motorController.OnGameStart();
        }

        public override void OnGameOver()
        {

        }

        internal float GetResistance(SlotType slotType_1, SlotType slotType_2)
        {
            return _motorController.GetResistance((slotType_1, slotType_2));
        }

        internal void AddReading(SlotType slotType1, SlotType slotType2, float value)
        {
            if (_calculatedSlotList.Contains((slotType1, slotType2)))
            {
                return;
            }

            GetView<GameView>().AddReading(slotType1, slotType2, value);
            _calculatedSlotList.Add((slotType1, slotType2));
        }

        internal void OnSubmitted(bool choice)
        {
            GetView<GameView>().ShowGameOver(_calculatedSlotList.Count == 2 && choice);
        }
        #endregion Public Methods
    }
}
