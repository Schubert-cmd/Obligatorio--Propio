using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageCargoAdicional
{
    public class EliminarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public EliminarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public int IdCargo { get; set; }

        public CargoAdicional? CargoAdicional { get; private set; }
        public IList<CargoAdicional> CargosAdicionales { get; private set; } = new List<CargoAdicional>();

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

            CargoAdicional = await _dbContext.CargosAdicionales
                .AsNoTracking()
                .Include(cargo => cargo.Contratacion)
                .FirstOrDefaultAsync(cargo => cargo.IdCargo == id.Value);
            if (CargoAdicional is null)
            {
                return NotFound();
            }

            IdCargo = CargoAdicional.IdCargo;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var cargo = await _dbContext.CargosAdicionales.FindAsync(IdCargo);
            if (cargo is null)
            {
                return NotFound();
            }

            _dbContext.CargosAdicionales.Remove(cargo);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
