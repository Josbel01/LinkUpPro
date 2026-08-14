using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class PublicacionEntityConfiguration : IEntityTypeConfiguration<Publicacion>
    {
        public void Configure(EntityTypeBuilder<Publicacion> builder)
        {
            #region Basic configuration
            builder.HasKey(x => x.Id);
            builder.ToTable("Publicaciones");
            #endregion

            #region Property configurations
            builder.Property(p => p.UsuarioId).IsRequired().HasMaxLength(450);
            builder.Property(p => p.Contenido).IsRequired().HasMaxLength(1000);
            builder.Property(p => p.TipoContenido).IsRequired();
            builder.Property(p => p.ImagenPath).HasMaxLength(500);
            builder.Property(p => p.EnlaceYouTube).HasMaxLength(500);
            builder.Property(p => p.Privacidad).IsRequired();
            builder.Property(p => p.PermiteComentarios).IsRequired();
            builder.Property(p => p.FechaCreacion).IsRequired();
            builder.Property(p => p.Eliminada).IsRequired();
            #endregion

            #region Relationships
            builder.HasMany<Comentario>(p => p.Comentarios)
                .WithOne(c => c.Publicacion)
                .HasForeignKey(c => c.PublicacionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany<Reaccion>(p => p.Reacciones)
                .WithOne(r => r.Publicacion)
                .HasForeignKey(r => r.PublicacionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany<Notificacion>(p => p.Notificaciones)
                .WithOne(n => n.Publicacion)
                .HasForeignKey(n => n.PublicacionId)
                .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}