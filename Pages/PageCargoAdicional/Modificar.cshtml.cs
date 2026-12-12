using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageCargoAdicional
{
    public class ModificarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public ModificarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public CargoAdicional? CargoAdicional { get; set; }

        public IList<CargoAdicional> CargosAdicionales { get; private set; } = new List<CargoAdicional>();
        public IList<Contratacion> Contrataciones { get; private set; } = new List<Contratacion>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id is null)
            {
                CargosAdicionales = await _dbContext.CargosAdicionales
                    .AsNoTracking()
                    .Include(cargo => cargo.Contratacion)
                    .OrderBy(cargo => cargo.IdCargo)
                    .ToListAsync();
                return Page();
            }

            CargoAdicional = await _dbContext.CargosAdicionales.FindAsync(id.Value);
            if (CargoAdicional is null)
            {
                return NotFound();
            }

            await CargarContratacionesAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (CargoAdicional is null)
            {
                return BadRequest();
            }

            if (!await _dbContext.Contrataciones.AnyAsync(item => item.IdContratacion == CargoAdicional.IdContratacion))
            {
                ModelState.AddModelError("CargoAdicional.IdContratacion", "Seleccione una contratación válida.");
            }

            if (!ModelState.IsValid)
            {
                await CargarContratacionesAsync();
                return Page();
            }

            var cargo = await _dbContext.CargosAdicionales.FindAsync(CargoAdicional.IdCargo);
            if (cargo is null)
            {
                return NotFound();
            }

            cargo.Motivo = CargoAdicional.Motivo;
            cargo.Importe = CargoAdicional.Importe;
            cargo.IdContratacion = CargoAdicional.IdContratacion;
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
