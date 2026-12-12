using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageContratacion
{
    public class ListarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public ListarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        public IList<Contratacion> Contrataciones { get; private set; } = new List<Contratacion>();

        public async Task OnGetAsync()
        {
            Contrataciones = await _dbContext.Contrataciones
                .AsNoTracking()
                .Include(contratacion => contratacion.Pagos)
                .Include(contratacion => contratacion.CargosAdicionales)
                .OrderByDescending(contratacion => contratacion.FechaContratacion)
                .ToListAsync();
        }
    }
}
