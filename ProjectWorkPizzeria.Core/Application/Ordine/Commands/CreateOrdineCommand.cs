using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace ProjectWorkPizzeria.Core.Application.Ordine.Commands;

public class CreateOrdineCommand : IRequest<int>
{
    public int TavoloId { get; set; }
    public int NumOspiti { get; set; }

    public class Handler : IRequestHandler<CreateOrdineCommand, int>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateOrdineCommand request, CancellationToken ct)
        {
            var tavolo = await _context.Tavoli
                .FirstOrDefaultAsync(t => t.Id == request.TavoloId, ct);

            if (tavolo == null)
            {
                // errore
            }

            if (tavolo.Stato == StatoTavolo.Occupato.ToString())
            {
                // errore
            }

            if (request.NumOspiti < 1)
            {
                // errore
            }

            var ordine = new Entities.Ordine
            {
                Tavolo_Id = request.TavoloId,
                Coperti = request.NumOspiti,
                Data_Ora_Apertura = DateTime.Now,
                Stato = StatoOrdine.Aperto.ToString(),
                Totale = 0.00M
            };

            _context.Ordini.Add(ordine);
            await _context.SaveChangesAsync(ct);

            return ordine.Id;
        }
    }
}
