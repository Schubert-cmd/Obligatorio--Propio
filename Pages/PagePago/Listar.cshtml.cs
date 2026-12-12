using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PagePago
{
    public class ListarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public ListarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        public IList<Pago> Pagos { get; private set; } = new List<Pago>();

        public async Task OnGetAsync()
        {
            Pagos = await _dbContext.Pagos
                .AsNoTracking()
                .Include(pago => pago.Contratacion)
                .OrderBy(pago => pago.IdPago)
                .ToListAsync();
        }
    }
}
