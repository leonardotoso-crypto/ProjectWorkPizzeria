using ProjectWorkPizzeria.Core.Application.Articolo.Dtos;
using Microsoft.EntityFrameworkCore;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;

namespace ProjectWorkPizzeria.Core.Application.Articolo.Queries;

public class ListPizzeQuery : IRequest<List<ArticoloDto>>
{
    public SottotipoArticoloPizza Sottotipo { get; set; }

    public class Handler : IRequestHandler<ListPizzeQuery, List<ArticoloDto>>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<List<ArticoloDto>> Handle(ListPizzeQuery request, CancellationToken ct)
        {
            string lettera = request.Sottotipo == SottotipoArticoloPizza.Bianca ? "A" : "M";

            return await _context.Articoli
                .Where(a => a.Tipo == TipoArticolo.Pizza.ToString() && a.Sotto_Tipo == request.Sottotipo.ToString())
                .OrderBy(a => a.Nome.Substring(0, 1).CompareTo(lettera) >= 0 ? 0 : 1)
                .ThenBy(a => a.Nome)
                .Select(t => new ArticoloDto(
                    t.Id,
                    t.Nome,
                    t.Prezzo_Base
                    ))
                .ToListAsync(ct);
        }
    }
}
