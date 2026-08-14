using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class SolicitudAmistadEntityConfiguration : IEntityTypeConfiguration<SolicitudAmistad>
    {
        public void Configure(EntityTypeBuilder<SolicitudAmistad> builder)
        {
            #region Basic configuration
            builder.HasKey(x => x.Id);
            builder.ToTable("SolicitudesAmistad");
            #endregion

            #region Property configurations
            builder.Property(s => s.EmisorId).IsRequired().HasMaxLength(450);
            builder.Property(s => s.ReceptorId).IsRequired().HasMaxLength(450);
            builder.Property(s => s.Estado).IsRequired();
            builder.Property(s => s.FechaEnvio).IsRequired();
            builder.Property(s => s.OcultaParaEmisor).IsRequired();
            #endregion

            #region Indexes
            // Solo puede haber una solicitud EnEspera por pareja (filtrado)
            // SQL Server permite indices filtrados via HasFilter
            builder.HasIndex(s => new { s.EmisorId, s.ReceptorId })
                .HasFilter("[Estado] = 1") // 1 = EnEspera
                .HasDatabaseName("IX_SolicitudAmistad_Pendiente");
            #endregion
        }
    }
}