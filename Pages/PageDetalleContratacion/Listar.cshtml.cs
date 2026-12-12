using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageDetalleContratacion
{
    public class ListarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public ListarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;
        public IList<DetalleContratacion> Detalles { get; private set; } = new List<DetalleContratacion>();
        public async Task OnGetAsync()
        {
            Detalles = await _dbContext.DetallesContratacion.AsNoTracking().Include(item => item.Contratacion).OrderBy(item => item.IdDetalle).ToListAsync();
        }
    }
}
