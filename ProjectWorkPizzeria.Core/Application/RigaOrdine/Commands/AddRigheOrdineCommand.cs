using Microsoft.EntityFrameworkCore;
using OneOf;
using ProjectWorkPizzeria.Core.Application.RigaOrdine.Dtos;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Common.Results;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;

namespace ProjectWorkPizzeria.Core.Application.RigaOrdine.Commands;

public class AddRigheOrdineCommand : IRequest<OneOf<bool, NotFoundResult, InvalidResult, NoContentResult>>
{
    public int OrdineId { get; set; }
    public List<int> ArticoliId { get; set; } = null!;

    public class Handler : IRequestHandler<AddRigheOrdineCommand, OneOf<bool, NotFoundResult, InvalidResult, NoContentResult>>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<OneOf<bool, NotFoundResult, InvalidResult, NoContentResult>> Handle(AddRigheOrdineCommand request, CancellationToken ct)
        {
            var ordine = await _context.Ordini
                .FirstOrDefaultAsync(t => t.Id == request.OrdineId, ct);

            if (ordine == null)
            {
                return new NotFoundResult("ordine.notFound");
            }

            if (ordine.Stato == StatoOrdine.Annullato.ToString() || ordine.Stato == StatoOrdine.Pagato.ToString())
            {
                return new InvalidResult("OrdineStato", "Stato non valido.");
            }

            if (request.ArticoliId.Count < 1)
            {
                return new NoContentResult("Articoli.Empty");
            }

            var articoli = await _context.Articoli
                .Where(a => request.ArticoliId.Contains(a.Id))
                .ToListAsync(ct);

            if (articoli.Count != request.ArticoliId.Count)
            {
                return new NotFoundResult("articoli.notFound");
            }

            var righe = new List<Entities.Riga_Ordine>();

            foreach (var a in articoli)
            {
                var riga = new Entities.Riga_Ordine
                {
                    Ordine_Id = request.OrdineId,
                    Articolo_Id = a.Id,
                    Data_Ora_Aggiunta = DateTime.Now,
                    Stato = StatoOrdine.Aperto.ToString(),
                    Prezzo_Unitario = a.Prezzo_Base
                };

                righe.Add(riga);
            }
            
            _context.RigheOrdine.AddRange(righe);
            await _context.SaveChangesAsync(ct);

            return true;
        }
    }
}
