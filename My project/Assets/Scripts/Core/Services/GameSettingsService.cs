using Core.Interfaces;
using Models;
using UnityEngine;

namespace Core.Services
{
    public class GameSettingsService : IGameSettingsService
    {
        public Settings Settings { get; set; }

        public GameSettingsService()
        {
            Debug.Log("GameSettingsService is alive.");
            Settings = new Settings()
            {
                MapSizeX = 50,
                MapSizeY = 50
            };
        }
    }
}