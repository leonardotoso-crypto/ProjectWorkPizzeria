using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectWorkPizzeria.Core.Entities;

namespace ProjectWorkPizzeria.Infrastricture.Context.Configurations;

public class RigaOrdineIngredienteConfiguration : IEntityTypeConfiguration<Riga_Ordine_Ingrediente>
{
    public void Configure(EntityTypeBuilder<Riga_Ordine_Ingrediente> builder)
    {
        builder.ToTable("RIGA_ORDINE_INGREDIENTE", t =>
        {
            t.HasCheckConstraint("CK_Ordine_Ingrediente_Tipo", "tipo IN ('Aggiunta', 'Rimozione')");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");

        builder.Property(x => x.Riga_Ordine_Id)
            .HasColumnName("riga_ordine_id")
            .IsRequired();

        builder.Property(x => x.Ingrediente_Id)
            .HasColumnName("ingrediente_id")
            .IsRequired();

        builder.Property(x => x.Tipo)
            .HasColumnName("tipo")
            .IsUnicode(false)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.Prezzo_Applicato)
            .HasColumnName("prezzo_applicato")
            .HasPrecision(10, 2)
            .IsRequired();

        builder.HasOne(x => x.RigaOrdine)
            .WithMany(x => x.RigaOrdineIngredienti)
            .HasForeignKey(x => x.Riga_Ordine_Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Ingrediente)
            .WithMany(x => x.RigaOrdineIngredienti)
            .HasForeignKey(x => x.Ingrediente_Id)
            .OnDelete(DeleteBehavior.NoAction);
    }
}