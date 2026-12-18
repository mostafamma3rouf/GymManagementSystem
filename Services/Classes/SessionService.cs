using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.Entities;
using GymManagementSystem.Entities.Enums;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Member;
using GymManagementSystem.ViewModels.Membership;
using GymManagementSystem.ViewModels.Session;

namespace GymManagementSystem.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IGenericRepository<Session> sessionRepo;
        private readonly IMapper mapper;
        private readonly IGenericRepository<Trainer> trainerRepo;

        public SessionService(IGenericRepository<Session> sessionRepo,
                              IMapper mapper,
                              IGenericRepository<Trainer> trainerRepo)
        {
            this.sessionRepo = sessionRepo;
            this.mapper = mapper;
            this.trainerRepo = trainerRepo;
        }

        public async Task<bool> AddSessionAsync(CreateSessionViewModel createSessionViewModel, CancellationToken ct = default)
        {
            if (await sessionRepo.AnyAsync(S => S.StartDate < DateTime.Now)) return false;
            if (await sessionRepo.AnyAsync(S => S.EndDate <= S.StartDate)) return false;
            if (await sessionRepo.AnyAsync(S => S.Capacity < 1 || S.Capacity > 25)) return false;
            
            var trainerExists = await trainerRepo.AnyAsync(T => T.Id == createSessionViewModel.TrainerId);
            if (!trainerExists) return false;

            var session = mapper.Map<Session>(createSessionViewModel);
            var result = await sessionRepo.AddAsync(session, ct) > 0;
            return result;
        }
        public async Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct = default)
        {
            var sessions = await sessionRepo.GetAllAsync(ct);
            var sessionVM = mapper.Map<IEnumerable<SessionViewModel>>(sessions);
            return sessionVM;
        }
        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id);
            if (session is null) return false;

            if (session.StartDate <= DateTime.Now) return false;

            await sessionRepo.DeleteAsync (session);
            return await sessionRepo.UpdateAsync(ct) > 0;
        }
        public async Task<SessionViewModel> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if (session is null) return null;

            var sessionVM = mapper.Map<SessionViewModel>(session);
            return sessionVM;
        }
        public async Task<IEnumerable<TrainerSelectViewModel>> GetTraniersForDropDawnAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetAllAsync(ct);
            return mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }
        public async Task<UpdateSessionViewModel> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetFirstOrDefault(S => S.Id == id, ct: ct);
            if (session is null) return null;

            var sessionVM = mapper.Map<UpdateSessionViewModel>(session);
            return sessionVM;
        }
        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetFirstOrDefault(S => S.Id == id, ct: ct);
            if (session is null) return false;

            if (updateSession.StartDate < DateTime.Now) return false;
            if (updateSession.EndDate <= updateSession.StartDate) return false;

            var trainerExists = await trainerRepo.AnyAsync(T => T.Id == updateSession.TrainerId);
            if (!trainerExists) return false;

            mapper.Map(updateSession, session);
            return await sessionRepo.UpdateAsync(ct) > 0;
        }
    }
}
