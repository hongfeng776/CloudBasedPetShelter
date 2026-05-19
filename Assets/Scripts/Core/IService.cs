using System.Threading.Tasks;

namespace CloudBasedPetShelter.Core
{
    public interface IService
    {
        bool IsInitialized { get; }
        Task InitializeAsync();
        void Shutdown();
    }

    public interface IUpdateable
    {
        void Update();
    }

    public interface ILateUpdateable
    {
        void LateUpdate();
    }

    public interface IFixedUpdateable
    {
        void FixedUpdate();
    }
}
