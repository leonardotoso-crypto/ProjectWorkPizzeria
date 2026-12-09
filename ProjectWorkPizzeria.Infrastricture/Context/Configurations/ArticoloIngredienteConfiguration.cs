using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectWorkPizzeria.Core.Entities;

namespace ProjectWorkPizzeria.Infrastricture.Context.Configurations;

public class ArticoloIngredienteConfiguration : IEntityTypeConfiguration<Articolo_Ingrediente>
{
    public void Configure(EntityTypeBuilder<Articolo_Ingrediente> builder)
    {
        builder.ToTable("ARTICOLO_INGREDIENTE");

        builder.HasKey(x => new { x.Articolo_Id, x.Ingrediente_Id });

        builder.Property(x => x.Articolo_Id).HasColumnName("articolo_id");
        builder.Property(x => x.Ingrediente_Id).HasColumnName("ingrediente_id");

        builder.HasOne(x => x.Articolo)
            .WithMany(x => x.ArticoloIngredienti)
            .HasForeignKey(x => x.Articolo_Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Ingrediente)
            .WithMany(x => x.ArticoloIngredienti)
            .HasForeignKey(x => x.Ingrediente_Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}