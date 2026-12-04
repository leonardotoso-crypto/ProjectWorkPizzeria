using Microsoft.EntityFrameworkCore;
using ProjectWorkPizzeria.Core.Entities;

namespace ProjectWorkPizzeria.Core.Context;

public interface IMainContext : IDbContext
{
    DbSet<Articolo> Articoli { get; }
    DbSet<Articolo_Ingrediente> ArticoloIngredienti { get; }
    DbSet<Ingrediente> Ingredienti { get; }
    DbSet<Ordine> Ordini { get; }
    DbSet<Riga_Ordine> RigheOrdine { get; }
    DbSet<Riga_Ordine_Ingrediente> RigaOrdineIngredienti { get; }
    DbSet<Tavolo> Tavoli { get; }
}
