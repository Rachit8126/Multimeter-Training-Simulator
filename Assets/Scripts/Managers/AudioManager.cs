using UnityEngine;
using Utils;

namespace MultimeterTrainingSimulator
{
    public enum SfxType
    {
        BEEP
    }

    public class AudioManager : SingletonUtility<AudioManager>
    {
        #region Inspector Variables
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _beepClip;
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
        internal void PlaySfx(SfxType sfxType)
        {
            switch (sfxType)
            {
                case SfxType.BEEP:
                    _audioSource.PlayOneShot(_beepClip);
                    break;
            }
        }
        #endregion Public Methods
    }
}
