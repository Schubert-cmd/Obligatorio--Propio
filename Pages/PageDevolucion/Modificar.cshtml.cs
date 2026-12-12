using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageDevolucion
{
    public class ModificarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public ModificarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;
        [BindProperty] public Devolucion? Devolucion { get; set; }
        public IList<Devolucion> Devoluciones { get; private set; } = new List<Devolucion>();
        public IList<Deposito> Depositos { get; private set; } = new List<Deposito>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id is null)
            {
                Devoluciones = await _dbContext.Devoluciones.AsNoTracking().Include(item => item.Deposito).OrderBy(item => item.IdDevolucion).ToListAsync();
                return Page();
            }
            Devolucion = await _dbContext.Devoluciones.FindAsync(id.Value);
            if (Devolucion is null) return NotFound();
            await CargarDepositosAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Devolucion is null) return BadRequest();
            if (!await _dbContext.Depositos.AnyAsync(item => item.IdDeposito == Devolucion.IdDeposito))
                ModelState.AddModelError("Devolucion.IdDeposito", "Seleccione un depósito válido.");
            if (!ModelState.IsValid) { await CargarDepositosAsync(); return Page(); }
            var devolucion = await _dbContext.Devoluciones.FindAsync(Devolucion.IdDevolucion);
            if (devolucion is null) return NotFound();
            devolucion.IdDeposito = Devolucion.IdDeposito;
            devolucion.FechaDevolucion = Devolucion.FechaDevolucion;
            devolucion.Observaciones = Devolucion.Observaciones;
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }

        private async Task CargarDepositosAsync() => Depositos = await _dbContext.Depositos.AsNoTracking().OrderBy(item => item.NombreEquipo).ToListAsync();
    }
}
