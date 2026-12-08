using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace ProjectWorkPizzeria.Core.Application.RigaOrdine.Commands;

public class AddRigheOrdineCommand : IRequest<bool>
{
    public int OrdineId { get; set; }
    public List<int> ArticoliId { get; set; } = null!;

    public class Handler : IRequestHandler<AddRigheOrdineCommand, bool>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(AddRigheOrdineCommand request, CancellationToken ct)
        {
            var ordine = await _context.Ordini
                .FirstOrDefaultAsync(t => t.Id == request.OrdineId, ct);

            if (ordine == null)
            {
                // errore
            }

            if (ordine.Stato == StatoOrdine.Annullato.ToString() || ordine.Stato == StatoOrdine.Pagato.ToString())
            {
                // errore
            }

            if (request.ArticoliId.Count < 1)
            {
                // errore
            }

            var articoli = await _context.Articoli
                .Where(a => request.ArticoliId.Contains(a.Id))
                .ToListAsync(ct);

            if (articoli.Count != request.ArticoliId.Count)
            {
                // errore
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
