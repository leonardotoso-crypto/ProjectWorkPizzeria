using Microsoft.EntityFrameworkCore;
using ProjectWorkPizzeria.Core.Application.Ordine.Commands;
using ProjectWorkPizzeria.Core.Application.Ordine.Dtos;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectWorkPizzeria.Core.Application.Ordine.Queries;

public class GetOrdineQuery : IRequest<OrdineDto>
{
    public int TavoloId { get; set; }

    public class Handler : IRequestHandler<GetOrdineQuery, OrdineDto>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<OrdineDto> Handle(GetOrdineQuery request, CancellationToken ct)
        {
            var tavolo = await _context.Tavoli
                .FirstOrDefaultAsync(t => t.Id == request.TavoloId, ct);

            if (tavolo == null)
            {
                // errore
            }

            if (tavolo.Stato == StatoTavolo.Libero.ToString())
            {
                // errore
            }

            var ordine = await _context.Ordini
                .FirstOrDefaultAsync(o => o.Tavolo_Id == request.TavoloId && o.Stato == StatoOrdine.Aperto.ToString() && o.Stato == StatoOrdine.Completato.ToString(), ct)

            

        }
    }
}
