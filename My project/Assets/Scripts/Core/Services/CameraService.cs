using Core.Interfaces;
using UnityEngine;
using VContainer;

namespace Core.Services
{
    public class CameraService : ICameraService
    {
        [Inject]
        public Camera camera;
        
        public void SetCameraPosition(float posX, float posY,  bool smooth = true)
        {
            camera.transform.position = new Vector3(posX, posX, camera.transform.position.z);
        }

        public void SetCameraPosition(Vector2 pos, bool smooth = true)
            => SetCameraPosition(pos.x, pos.y, smooth);
    }
}
