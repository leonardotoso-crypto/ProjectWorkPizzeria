using Microsoft.EntityFrameworkCore;
using OneOf;
using ProjectWorkPizzeria.Core.Application.Ordine.Dtos;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Common.Results;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;

namespace ProjectWorkPizzeria.Core.Application.Ordine.Queries;

public class GetOrdineQuery : IRequest<OneOf<OrdineDto, NotFoundResult, InvalidResult>>
{
    public int TavoloId { get; set; }

    public class Handler : IRequestHandler<GetOrdineQuery, OneOf<OrdineDto, NotFoundResult, InvalidResult>>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<OneOf<OrdineDto, NotFoundResult, InvalidResult>> Handle(GetOrdineQuery request, CancellationToken ct)
        {
            var tavolo = await _context.Tavoli
                .FirstOrDefaultAsync(t => t.Id == request.TavoloId, ct);

            if (tavolo == null)
            {
                return new NotFoundResult("tavolo.notFound");
            }

            if (tavolo.Stato == StatoTavolo.Libero.ToString())
            {
                return new InvalidResult("StatoTavolo", "Stato non valido.");
            }

            var ordine = await _context.Ordini
                .FirstOrDefaultAsync(o => o.Tavolo_Id == request.TavoloId && 
                    (o.Stato == StatoOrdine.Aperto.ToString() || o.Stato == StatoOrdine.Completato.ToString()), ct);

            if (ordine == null)
            {
                return new NotFoundResult("ordine.notFound");
            }

            var rigaOrdine = await _context.RigheOrdine
                .Where(r => r.Ordine_Id == ordine.Id)
                .OrderBy(r => r.Data_Ora_Aggiunta)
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
                    .ToListAsync(ct);

            decimal totale = rigaOrdine.Sum(r => r.Prezzo + r.AggiunteERimozioni.Sum(a => a.Prezzo));

            return new OrdineDto(ordine.Id, ordine.Tavolo.Numero, ordine.Coperti, totale, rigaOrdine);
        }
    }
}
