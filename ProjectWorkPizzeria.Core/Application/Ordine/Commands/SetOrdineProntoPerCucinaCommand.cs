using OneOf;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Common.Results;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace ProjectWorkPizzeria.Core.Application.Ordine.Commands;

public class SetOrdineProntoPerCucinaCommand : IRequest<OneOf<bool, NotFoundResult, InvalidResult>>
{
    public int OrdineId { get; set; }

    public class Handler : IRequestHandler<SetOrdineProntoPerCucinaCommand, OneOf<bool, NotFoundResult, InvalidResult>>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<OneOf<bool, NotFoundResult, InvalidResult>> Handle(SetOrdineProntoPerCucinaCommand request, CancellationToken ct)
        {
            var ordine = await _context.Ordini
                .Include(t => t.RigheOrdine)
                .FirstOrDefaultAsync(t => t.Id == request.OrdineId, ct);

            if (ordine == null)
            {
                return new NotFoundResult("ordine.notFound");
            }

            ordine.Pronto_Per_Cucina = true;

            await _context.SaveChangesAsync(ct);

            return true;
        }
    }
}
