using UnityEngine;

namespace Core.Interfaces
{
    public interface ICameraService
    {
        public void SetCameraPosition(float posX, float posY, bool smooth = true);
        public void SetCameraPosition(Vector2 pos, bool smooth = true);
    }
}