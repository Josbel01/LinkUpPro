using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Contexts;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class BarcoRepository : GenericRepository<Barco>, IBarcoRepository
    {
        public BarcoRepository(ApplicationContext context) : base(context)
        {
        }
    }
}