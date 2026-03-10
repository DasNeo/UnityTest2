using Models;

namespace Core.Interfaces
{
    public interface IGameSettingsService
    {
        public Settings Settings { get; set; }
    }
}