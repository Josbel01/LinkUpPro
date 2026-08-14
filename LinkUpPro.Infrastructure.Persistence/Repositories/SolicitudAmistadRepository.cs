using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Contexts;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class SolicitudAmistadRepository : GenericRepository<SolicitudAmistad>, ISolicitudAmistadRepository
    {
        public SolicitudAmistadRepository(ApplicationContext context) : base(context)
        {
        }
    }
}