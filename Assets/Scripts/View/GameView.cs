using Common;
using MultimeterTrainingSimulator.Model;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace MultimeterTrainingSimulator.View
{
    public class GameView : EntityView
    {
        #region Inspector Variables
        [SerializeField] private List<TextMeshProUGUI> readingsTextList;
        #endregion Inspector Variables

        #region Public Variables
        #endregion Public Variables

        #region Private Variables
        private int currentReadingIndex;
        #endregion Private Variables

        #region Private Methods
        private string GetFormatedWireName(SlotType slotType)
        {
            string name = slotType.ToString();
            name = name.Replace('_', ' ');
            return name;
        }
        #endregion Private Methods

        #region Public Methods
        public override void OnGameStart()
        {
            currentReadingIndex = 0;
        }

        public override void OnGameOver()
        {

        }

        internal void AddReading(SlotType slotType1, SlotType slotType2, float value)
        {
            string slotName1 = GetFormatedWireName(slotType1);
            string slotName2 = GetFormatedWireName(slotType2);

            readingsTextList[currentReadingIndex].text = $"{slotName1} + {slotName2} = {value}MΩ";

            currentReadingIndex++;
        }

        internal void ClearReadings()
        {
            foreach (var readingText in readingsTextList)
            {
                readingText.text = "";
            }
        }
        #endregion Public Methods
    }
}
