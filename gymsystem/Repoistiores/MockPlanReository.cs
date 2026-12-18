using gymsystem.Entities;

namespace gymsystem.Repoistiores
{
    public class MockPlanReository : IPlanRepoistiores
    {
        public Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Plan> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateAsync(Plan plan, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateAsync(CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
