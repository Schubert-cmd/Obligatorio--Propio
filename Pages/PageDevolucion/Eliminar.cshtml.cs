using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageDevolucion
{
    public class EliminarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public EliminarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;
        [BindProperty] public int IdDevolucion { get; set; }
        public Devolucion? Devolucion { get; private set; }
        public IList<Devolucion> Devoluciones { get; private set; } = new List<Devolucion>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id is null)
            {
                Devoluciones = await _dbContext.Devoluciones.AsNoTracking().Include(item => item.Deposito).OrderBy(item => item.IdDevolucion).ToListAsync();
                return Page();
            }
            Devolucion = await _dbContext.Devoluciones.AsNoTracking().Include(item => item.Deposito).FirstOrDefaultAsync(item => item.IdDevolucion == id.Value);
            if (Devolucion is null) return NotFound();
            IdDevolucion = Devolucion.IdDevolucion;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var devolucion = await _dbContext.Devoluciones.FindAsync(IdDevolucion);
            if (devolucion is null) return NotFound();
            _dbContext.Devoluciones.Remove(devolucion);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
