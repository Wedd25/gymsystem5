using gymsystem.Entities;
using gymsystem.Repoistiores;

namespace gymsystem.Controllers
{
    internal class planRepoistiores : IPlanRepoistiores
    {
        public Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}