using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageTipoEquipamiento
{
    public class ListarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public ListarModel(ObligatorioDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IList<TipoEquipamiento> TiposEquipamiento { get; private set; } = new List<TipoEquipamiento>();

        public async Task OnGetAsync()
        {
            TiposEquipamiento = await _dbContext.TipoEquipamientos
                .AsNoTracking()
                .OrderBy(tipo => tipo.Nombre)
                .ToListAsync();
        }
    }
}
