using Microsoft.EntityFrameworkCore;
using ProjectWorkPizzeria.Core.Application.Ordine.Dtos;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;

namespace ProjectWorkPizzeria.Core.Application.Ordine.Queries;

public class ListOrdiniCucinaQuery : IRequest<List<OrdineCucinaDto>>
{
    public class Handler : IRequestHandler<ListOrdiniCucinaQuery, List<OrdineCucinaDto>>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<List<OrdineCucinaDto>> Handle(ListOrdiniCucinaQuery request, CancellationToken ct)
        {
            var statoAperto = StatoOrdine.Aperto.ToString();

            return await _context.Ordini
                .AsNoTracking()
                .AsSplitQuery()
                .Where(or => or.Pronto_Per_Cucina == true)
                .OrderBy(or => or.Data_Ora_Apertura)
                .Select(or => new OrdineCucinaDto(
                    or.Id,
                    or.Tavolo.Numero,
                    or.RigheOrdine
                        .Where(r => r.Stato == statoAperto) 
                        .OrderBy(r => r.Data_Ora_Aggiunta)
                        .Select(r => new RigaOrdineCucinaDto(
                            r.Id,
                            r.Articolo.Nome,
                            r.Note,
                            r.RigaOrdineIngredienti
                                .OrderBy(ro => ro.Tipo)
                                .ThenBy(ro => ro.Ingrediente.Nome)
                                .Select(ro => new RigaOrdineIngredienteCucinaDto(
                                    ro.Id,
                                    ro.Ingrediente.Nome,
                                    ro.Tipo))
                                .ToList()))
                            .ToList()))
                .ToListAsync(ct);
        }
    }
}
