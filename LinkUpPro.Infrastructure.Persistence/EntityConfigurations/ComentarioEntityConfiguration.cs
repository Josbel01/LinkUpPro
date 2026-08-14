using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class ComentarioEntityConfiguration : IEntityTypeConfiguration<Comentario>
    {
        public void Configure(EntityTypeBuilder<Comentario> builder)
        {
            #region Basic configuration
            builder.HasKey(x => x.Id);
            builder.ToTable("Comentarios");
            #endregion

            #region Property configurations
            builder.Property(c => c.UsuarioId).IsRequired().HasMaxLength(450);
            builder.Property(c => c.PublicacionId).IsRequired();
            builder.Property(c => c.Contenido).IsRequired().HasMaxLength(500);
            builder.Property(c => c.FechaCreacion).IsRequired();
            builder.Property(c => c.Eliminado).IsRequired();
            #endregion

            #region Relationships
            // Auto-referencial: respuestas anidadas
            builder.HasOne<Comentario>(c => c.ComentarioPadre)
                .WithMany(c => c.Respuestas)
                .HasForeignKey(c => c.ComentarioPadreId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany<Notificacion>(c => c.Notificaciones)
                .WithOne(n => n.Comentario)
                .HasForeignKey(n => n.ComentarioId)
                .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}