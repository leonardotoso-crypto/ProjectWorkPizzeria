using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectWorkPizzeria.Core.Entities;

namespace ProjectWorkPizzeria.Infrastricture.Context.Configurations;

public class RigaOrdineConfiguration : IEntityTypeConfiguration<Riga_Ordine>
{
    public void Configure(EntityTypeBuilder<Riga_Ordine> builder)
    {
        builder.ToTable("RIGA_ORDINE", t =>
        {
            t.HasCheckConstraint("CK_RigaOrdine_Stato", "stato IN ('Aperto', 'Completato', 'Annullato', 'Pagato')");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");

        builder.Property(x => x.Ordine_Id)
            .HasColumnName("ordine_id")
            .IsRequired();

        builder.Property(x => x.Articolo_Id)
            .HasColumnName("articolo_id")
            .IsRequired();

        builder.Property(x => x.Data_Ora_Aggiunta)
            .HasColumnName("data_ora_aggiunta")
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(x => x.Stato)
            .HasColumnName("stato")
            .IsUnicode(false)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Prezzo_Unitario)
            .HasColumnName("prezzo_unitario")
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(x => x.Note)
            .HasColumnName("note")
            .IsUnicode(false)
            .HasMaxLength(255)
            .IsRequired(false);

        builder.HasOne(x => x.Ordine)
            .WithMany(x => x.RigheOrdine)
            .HasForeignKey(x => x.Ordine_Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Articolo)
            .WithMany(x => x.RigheOrdine)
            .HasForeignKey(x => x.Articolo_Id)
            .OnDelete(DeleteBehavior.NoAction);
    }
}