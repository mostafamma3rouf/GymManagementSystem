using GymManagementSystem.ViewModels.Member;
using GymManagementSystem.ViewModels.Membership;
using GymManagementSystem.ViewModels.Session;

namespace GymManagementSystem.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct = default);
        Task<SessionViewModel> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> AddSessionAsync(CreateSessionViewModel createSession, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectViewModel>> GetTraniersForDropDawnAsync(CancellationToken ct = default);
        Task<UpdateSessionViewModel> GetSessionToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}
