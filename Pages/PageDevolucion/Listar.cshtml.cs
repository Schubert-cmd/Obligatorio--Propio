using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageDevolucion
{
    public class ListarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public ListarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;
        public IList<Devolucion> Devoluciones { get; private set; } = new List<Devolucion>();
        public async Task OnGetAsync()
        {
            Devoluciones = await _dbContext.Devoluciones.AsNoTracking().Include(item => item.Deposito).OrderByDescending(item => item.FechaDevolucion).ToListAsync();
        }
    }
}
