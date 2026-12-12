using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageContratacion
{
    public class CalcularSaldoModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public CalcularSaldoModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        public Contratacion Contratacion { get; private set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var contratacion = await _dbContext.Contrataciones
                .AsNoTracking()
                .Include(item => item.Pagos)
                .Include(item => item.CargosAdicionales)
                .FirstOrDefaultAsync(item => item.IdContratacion == id);
            if (contratacion is null)
            {
                return NotFound();
            }

            Contratacion = contratacion;
            return Page();
        }
    }
}
