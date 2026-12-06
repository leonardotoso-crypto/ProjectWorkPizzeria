using ProjectWorkPizzeria.Core.Application.Articolo.Dtos;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace ProjectWorkPizzeria.Core.Application.Articolo.Queries;

public class ListBevandeQuery : IRequest<List<ArticoloDto>>
{
    public SottotipoArticoloBevanda Sottotipo { get; set; }

    public class Handler : IRequestHandler<ListBevandeQuery, List<ArticoloDto>>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<List<ArticoloDto>> Handle(ListBevandeQuery request, CancellationToken ct)
        {
            string lettera = request.Sottotipo switch
            {
                SottotipoArticoloBevanda.Alcolica => "B",
                SottotipoArticoloBevanda.NonAlcolica => "A",
                SottotipoArticoloBevanda.Calda => "C"
            };

            return await _context.Articoli
                .Where(a => a.Tipo == TipoArticolo.Bevanda.ToString() && a.Sotto_Tipo == request.Sottotipo.ToString())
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
