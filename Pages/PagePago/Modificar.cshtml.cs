using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PagePago
{
    public class ModificarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public ModificarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public Pago? Pago { get; set; }

        public IList<Pago> Pagos { get; private set; } = new List<Pago>();
        public IList<Contratacion> Contrataciones { get; private set; } = new List<Contratacion>();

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

            Pago = await _dbContext.Pagos.FindAsync(id.Value);
            if (Pago is null)
            {
                return NotFound();
            }

            await CargarContratacionesAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Pago is null)
            {
                return BadRequest();
            }

            if (!await _dbContext.Contrataciones.AnyAsync(item => item.IdContratacion == Pago.IdContratacion))
            {
                ModelState.AddModelError("Pago.IdContratacion", "Seleccione una contratación válida.");
            }

            if (!ModelState.IsValid)
            {
                await CargarContratacionesAsync();
                return Page();
            }

            var pago = await _dbContext.Pagos.FindAsync(Pago.IdPago);
            if (pago is null)
            {
                return NotFound();
            }

            pago.Importe = Pago.Importe;
            pago.MedioPago = Pago.MedioPago;
            pago.IdContratacion = Pago.IdContratacion;
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }

        private async Task CargarContratacionesAsync()
        {
            Contrataciones = await _dbContext.Contrataciones
                .AsNoTracking()
                .OrderBy(item => item.IdContratacion)
                .ToListAsync();
        }
    }
}
