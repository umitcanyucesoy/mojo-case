using _Game.Scripts.Service;

namespace _Game.Scripts.Core.Input
{
    public interface IInputService : IService
    {
        public void SetEnabled(bool enabled);
    }
}
