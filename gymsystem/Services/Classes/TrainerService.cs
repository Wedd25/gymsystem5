using AutoMapper;
using gymsystem.Entities;
using gymsystem.Repositories.Interfaces;
using gymsystem.Services.Interfaces;
using gymsystem.ViewModels.TrainerViewModels;

namespace gymsystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(
            ITrainerRepository trainerRepository,
            IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, true, ct);
            if (trainer is null)
                return null;

            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var emailExists = await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct);
            if (emailExists)
                return false;

            var phoneExists = await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct);
            if (phoneExists)
                return false;

            var trainer = _mapper.Map<Trainer>(model);

            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, true, ct);
            if (trainer is null)
                return null;

            return _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var emailExists = await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != id, ct);
            if (emailExists)
                return false;

            var phoneExists = await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != id, ct);
            if (phoneExists)
                return false;

            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, false, ct);
            if (trainer is null)
                return false;

            _mapper.Map(model, trainer);

            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> RemoveTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, false, ct);
            if (trainer is null)
                return false;

            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }
    }
}