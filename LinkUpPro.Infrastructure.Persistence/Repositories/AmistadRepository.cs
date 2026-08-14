using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Contexts;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class AmistadRepository : GenericRepository<Amistad>, IAmistadRepository
    {
        public AmistadRepository(ApplicationContext context) : base(context)
        {
        }
    }
}