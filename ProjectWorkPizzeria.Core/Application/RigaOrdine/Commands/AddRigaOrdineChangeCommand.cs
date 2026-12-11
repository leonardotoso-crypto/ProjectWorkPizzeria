using Microsoft.EntityFrameworkCore;
using OneOf;
using ProjectWorkPizzeria.Core.Application.Ordine.Dtos;
using ProjectWorkPizzeria.Core.Application.RigaOrdine.Dtos;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Common.Results;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;

namespace ProjectWorkPizzeria.Core.Application.RigaOrdine.Commands;

public class AddRigaOrdineChangeCommand : IRequest<OneOf<RicalcoloTotaleDto, NotFoundResult, InvalidResult>>
{
    public int RigaOrdineId { get; set; }
    public string? Nota { get; set; }
    public List<ModificheDto>? Modifiche {  get; set; }
    public class Handler : IRequestHandler<AddRigaOrdineChangeCommand, OneOf<RicalcoloTotaleDto, NotFoundResult, InvalidResult>>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<OneOf<RicalcoloTotaleDto, NotFoundResult, InvalidResult>> Handle(AddRigaOrdineChangeCommand request, CancellationToken ct)
        {
            var rigaOrdine = await _context.RigheOrdine
               .FirstOrDefaultAsync(t => t.Id == request.RigaOrdineId, ct);

            if (rigaOrdine == null)
            {
                return new NotFoundResult("rigaOrdine.notFound");
            }

            if (rigaOrdine.Stato == StatoOrdine.Annullato.ToString() || 
                rigaOrdine.Stato == StatoOrdine.Pagato.ToString() || 
                rigaOrdine.Stato == StatoOrdine.Completato.ToString())
            {
                return new InvalidResult("RigaOrdineStato", "Stato non valido.");
            }

            var ordine = await _context.Ordini
                    .FirstOrDefaultAsync(o => o.Id == rigaOrdine.Ordine_Id, ct);

            if (ordine == null)
            {
                return new NotFoundResult("ordine.notFound");
            }

            decimal newTotale = ordine.Totale;

            if ( request.Nota == null && request.Modifiche.Count < 1)
            {
                var rigaOrdineDto1 = new RigaOrdineDto(
                    rigaOrdine.Id,
                    rigaOrdine.Articolo.Nome,
                    rigaOrdine.Articolo_Id,
                    rigaOrdine.Articolo.Tipo,
                    rigaOrdine.Prezzo_Unitario,
                    rigaOrdine.Note,
                    rigaOrdine.Stato,
                    []);

                return new RicalcoloTotaleDto(newTotale, rigaOrdineDto1);
            }

            if (request.Nota != null)
            {
                rigaOrdine.Note = request.Nota;

                await _context.SaveChangesAsync(ct);
            }

            request.Modifiche = request.Modifiche.Distinct().ToList();

            if (request.Modifiche.Count > 0)
            {
                List<int> ids = request.Modifiche.Select(m => m.Id).ToList();

                var ingredienti = await _context.Ingredienti
                    .Where(i => ids.Contains(i.Id))
                    .Select(i => new { i.Id, i.Costo_Aggiunta }) 
                    .ToListAsync(ct);

                if (ingredienti.Count != ids.Count)
                {
                    return new NotFoundResult("ingredienti.notFound");
                }

                var newModifiche = new List<Entities.Riga_Ordine_Ingrediente>();

                foreach (var mod in request.Modifiche)
                {
                    decimal costo = 0;

                    if (mod.Tipo == TipoIngredienteOrdine.Aggiunta.ToString())
                    {
                        var ingrediente = ingredienti.FirstOrDefault(i => i.Id == mod.Id);
                        if (ingrediente == null)
                        {
                            return new NotFoundResult("ingrediente.notFound");
                        }

                        costo = ingrediente.Costo_Aggiunta;
                    }

                    var modifica = new Entities.Riga_Ordine_Ingrediente
                    {
                        Riga_Ordine_Id = request.RigaOrdineId,
                        Ingrediente_Id = mod.Id,
                        Tipo = mod.Tipo,
                        Prezzo_Applicato = costo
                    };

                    newModifiche.Add(modifica);
                }

                _context.RigaOrdineIngredienti.AddRange(newModifiche);
                await _context.SaveChangesAsync(ct);

                newTotale = await _context.RigheOrdine
                    .Where(r => r.Ordine_Id == rigaOrdine.Ordine_Id)
                    .SumAsync(r => r.Prezzo_Unitario + r.RigaOrdineIngredienti.Sum(i => i.Prezzo_Applicato), ct);

                ordine.Totale = newTotale;
                await _context.SaveChangesAsync(ct);
            }

            var rigaOrdineDto = await _context.RigheOrdine
                .Where(r => r.Id == rigaOrdine.Id)
                .Select(r => new RigaOrdineDto(
                    r.Id,
                    r.Articolo.Nome,
                    r.Articolo_Id,
                    r.Articolo.Tipo,
                    r.Prezzo_Unitario,
                    r.Note,
                    r.Stato,
                    r.RigaOrdineIngredienti
                        .OrderBy(ro => ro.Tipo)
                        .ThenBy(ro => ro.Ingrediente.Nome)
                        .Select(ro => new RigaOrdineIngredienteDto(
                            ro.Id,
                            ro.Ingrediente.Nome,
                            ro.Tipo,
                            ro.Prezzo_Applicato))
                        .ToList()))
                .FirstOrDefaultAsync(ct);

            return new RicalcoloTotaleDto(newTotale, rigaOrdineDto);
        }
    }
}
