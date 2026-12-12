using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageEmpresa
{
    public class ListarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public ListarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        public IList<Empresa> Empresas { get; private set; } = new List<Empresa>();

        public async Task OnGetAsync()
        {
            Empresas = await _dbContext.Empresas
                .AsNoTracking()
                .OrderBy(item => item.IdEmpresa)
                .ToListAsync();
        }
    }
}
