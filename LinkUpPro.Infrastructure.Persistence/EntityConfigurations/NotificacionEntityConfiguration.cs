using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class NotificacionEntityConfiguration : IEntityTypeConfiguration<Notificacion>
    {
        public void Configure(EntityTypeBuilder<Notificacion> builder)
        {
            #region Basic configuration
            builder.HasKey(x => x.Id);
            builder.ToTable("Notificaciones");
            #endregion

            #region Property configurations
            builder.Property(n => n.UsuarioDestinatarioId).IsRequired().HasMaxLength(450);
            builder.Property(n => n.UsuarioEmisorId).IsRequired().HasMaxLength(450);
            builder.Property(n => n.TipoNotificacion).IsRequired();
            builder.Property(n => n.PublicacionId).IsRequired();
            builder.Property(n => n.Leida).IsRequired();
            builder.Property(n => n.FechaCreacion).IsRequired();
            #endregion
        }
    }
}