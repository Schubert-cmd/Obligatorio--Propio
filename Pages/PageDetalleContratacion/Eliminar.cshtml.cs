using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageDetalleContratacion
{
    public class EliminarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public EliminarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;
        [BindProperty] public int IdDetalle { get; set; }
        public DetalleContratacion? Detalle { get; private set; }
        public IList<DetalleContratacion> Detalles { get; private set; } = new List<DetalleContratacion>();
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id is null)
            {
                Detalles = await _dbContext.DetallesContratacion.AsNoTracking().Include(item => item.Contratacion).OrderBy(item => item.IdDetalle).ToListAsync();
                return Page();
            }
            Detalle = await _dbContext.DetallesContratacion.AsNoTracking().Include(item => item.Contratacion).FirstOrDefaultAsync(item => item.IdDetalle == id.Value);
            if (Detalle is null) return NotFound();
            IdDetalle = Detalle.IdDetalle;
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            var detalle = await _dbContext.DetallesContratacion.FindAsync(IdDetalle);
            if (detalle is null) return NotFound();
            _dbContext.DetallesContratacion.Remove(detalle);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
