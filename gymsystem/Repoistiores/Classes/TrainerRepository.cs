using gymsystem.Contexts;
using gymsystem.Entities; 
using gymsystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace gymsystem.Repositories.Classes 
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Trainers
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Trainer?> FirstOrDefaultAsync(
            Expression<Func<Trainer, bool>> predicate,
            bool asNoTracking = false,
            CancellationToken ct = default)
        {
            IQueryable<Trainer> query = _dbContext.Trainers;

            if (asNoTracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AnyAsync(predicate, ct);
        }

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            await _dbContext.Trainers.AddAsync(trainer, ct);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Remove(trainer);
            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}