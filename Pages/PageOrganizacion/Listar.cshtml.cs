using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageOrganizacion
{
    public class ListarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public ListarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        public IList<Organizacion> Organizaciones { get; private set; } = new List<Organizacion>();

        public async Task OnGetAsync()
        {
            Organizaciones = await _dbContext.Organizaciones
                .AsNoTracking()
                .OrderBy(item => item.IdOrganizacion)
                .ToListAsync();
        }
    }
}
