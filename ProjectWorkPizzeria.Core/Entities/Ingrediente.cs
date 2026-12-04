namespace ProjectWorkPizzeria.Core.Entities;

public class Ingrediente
{
    public int Id { get; set; }
    public string Nome { get; set; } = null!;
    public decimal Costo_Aggiunta { get; set; }
    public string Tipo { get; set; } = null!;

    public ICollection<Articolo_Ingrediente> ArticoloIngredienti { get; set; } = [];
    public ICollection<Riga_Ordine_Ingrediente> RigaOrdineIngredienti { get; set; } = [];
}
