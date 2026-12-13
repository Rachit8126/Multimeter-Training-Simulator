using UnityEngine;

namespace MultimeterTrainingSimulator
{
    public interface ISocket
    {
        public void OnFilled();
        public Vector3 GetAttachmentPosition();
    }
}
