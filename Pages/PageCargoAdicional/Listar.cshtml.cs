using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageCargoAdicional
{
    public class ListarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public ListarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        public IList<CargoAdicional> CargosAdicionales { get; private set; } = new List<CargoAdicional>();

        public async Task OnGetAsync()
        {
            CargosAdicionales = await _dbContext.CargosAdicionales
                .AsNoTracking()
                .Include(cargo => cargo.Contratacion)
                .OrderBy(cargo => cargo.IdCargo)
                .ToListAsync();
        }
    }
}
