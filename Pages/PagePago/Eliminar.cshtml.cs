using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PagePago
{
    public class EliminarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public EliminarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public int IdPago { get; set; }

        public Pago? Pago { get; private set; }
        public IList<Pago> Pagos { get; private set; } = new List<Pago>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id is null)
            {
                Pagos = await _dbContext.Pagos
                    .AsNoTracking()
                    .Include(pago => pago.Contratacion)
                    .OrderBy(pago => pago.IdPago)
                    .ToListAsync();
                return Page();
            }

            Pago = await _dbContext.Pagos
                .AsNoTracking()
                .Include(pago => pago.Contratacion)
                .FirstOrDefaultAsync(pago => pago.IdPago == id.Value);
            if (Pago is null)
            {
                return NotFound();
            }

            IdPago = Pago.IdPago;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var pago = await _dbContext.Pagos.FindAsync(IdPago);
            if (pago is null)
            {
                return NotFound();
            }

            _dbContext.Pagos.Remove(pago);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
