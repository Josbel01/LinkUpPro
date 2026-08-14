using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Contexts;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class ReaccionRepository : GenericRepository<Reaccion>, IReaccionRepository
    {
        public ReaccionRepository(ApplicationContext context) : base(context)
        {
        }
    }
}