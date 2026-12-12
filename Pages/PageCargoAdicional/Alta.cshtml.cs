using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageCargoAdicional
{
    public class AltaModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public AltaModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public CargoAdicional CargoAdicional { get; set; } = new();

        public IList<Contratacion> Contrataciones { get; private set; } = new List<Contratacion>();

        public async Task OnGetAsync() => await CargarContratacionesAsync();

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Clear();
            _dbContext.CargosAdicionales.Add(CargoAdicional);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("Listar");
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
