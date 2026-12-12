using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageAsignacionUnidad
{
    public class ListarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public ListarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        public IList<AsignacionUnidad> AsignacionesUnidad { get; private set; } = new List<AsignacionUnidad>();

        public async Task OnGetAsync()
        {
            AsignacionesUnidad = await _dbContext.AsignacionesUnidad
                .AsNoTracking()
                .OrderBy(item => item.IdAsignacion)
                .ToListAsync();
        }
    }
}
