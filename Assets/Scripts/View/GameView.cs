using Common;
using MultimeterTrainingSimulator.Controller;
using MultimeterTrainingSimulator.Model;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace MultimeterTrainingSimulator.View
{
    public class GameView : EntityView
    {
        #region Inspector Variables
        [Header("Notepad")]
        [SerializeField] private List<TextMeshProUGUI> readingsTextList;
        [Header("Submission Panel")]
        [SerializeField] private Button _passButton;
        [SerializeField] private Button _failButton;
        [SerializeField] private Button _submitButton;
        [Header("Result Panel")]
        [SerializeField] private GameObject _passPanelObj;
        [SerializeField] private GameObject _failPanelObj;
        [SerializeField] private Button[] _retryButtonArray;
        [SerializeField] private Button[] _quitButtonArray;
        #endregion Inspector Variables

        #region Public Variables
        #endregion Public Variables

        #region Private Variables
        private Button _selectedResultButton;
        private int currentReadingIndex;
        #endregion Private Variables

        #region Private Methods
        private string GetFormatedWireName(SlotType slotType)
        {
            string name = slotType.ToString();
            name = name.Replace('_', ' ');
            return name;
        }

        private void OnQuitButtonClicked()
        {
            Application.Quit();
        }

        private void OnRetryButtonClicked()
        {
            Scene.Main.LoadScene();
        }

        private void OnSubmitButtonClicked()
        {
            GetController<GameController>().OnSubmitted(_selectedResultButton == _passButton);
        }

        private void OnFailButtonClicked()
        {
            if (_selectedResultButton)
            {
                _selectedResultButton.interactable = true;
            }

            _selectedResultButton = _failButton;
            _selectedResultButton.interactable = false;

            _submitButton.interactable = true;
        }

        private void OnPassButtonClicked()
        {
            if (_selectedResultButton)
            {
                _selectedResultButton.interactable = true;
            }

            _selectedResultButton = _passButton;
            _selectedResultButton.interactable = false;

            _submitButton.interactable = true;
        }

        public override void OnGameOver()
        {

        }
        #endregion Private Methods

        #region Public Methods
        public override void OnGameStart()
        {
            currentReadingIndex = 0;

            _passPanelObj.SetActive(false);
            _failPanelObj.SetActive(false);

            _submitButton.interactable = false;
            _passButton.interactable = true;
            _failButton.interactable = true;

            _passButton.onClick.AddListener(OnPassButtonClicked);
            _failButton.onClick.AddListener(OnFailButtonClicked);
            _submitButton.onClick.AddListener(OnSubmitButtonClicked);

            foreach (var retryButton in _retryButtonArray)
            {
                retryButton.onClick.AddListener(OnRetryButtonClicked);
            }

            foreach (var quitButton in _quitButtonArray)
            {
                quitButton.onClick.AddListener(OnQuitButtonClicked);
            }
        }

        internal void AddReading(SlotType slotType1, SlotType slotType2, float value)
        {
            string slotName1 = GetFormatedWireName(slotType1);
            string slotName2 = GetFormatedWireName(slotType2);

            readingsTextList[currentReadingIndex].text = $"{slotName1} + {slotName2} = {value} Ω";

            currentReadingIndex++;
        }

        internal void ClearReadings()
        {
            foreach (var readingText in readingsTextList)
            {
                readingText.text = "";
            }
        }

        internal void ShowGameOver(bool result)
        {
            if (result)
            {
                _passPanelObj.SetActive(true);
                return;
            }

            _failPanelObj.SetActive(true);
        }
        #endregion Public Methods
    }
}
