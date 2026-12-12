using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageAsignacionUnidad
{
    public class EliminarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public EliminarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public int IdAsignacion { get; set; }
        public AsignacionUnidad? AsignacionUnidad { get; private set; }
        public IList<AsignacionUnidad> AsignacionesUnidad { get; private set; } = new List<AsignacionUnidad>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id is null)
            {
                AsignacionesUnidad = await _dbContext.AsignacionesUnidad
                    .AsNoTracking()
                    .OrderBy(item => item.IdAsignacion)
                    .ToListAsync();
                return Page();
            }

            AsignacionUnidad = await _dbContext.AsignacionesUnidad
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.IdAsignacion == id.Value);
            if (AsignacionUnidad is null) return NotFound();
            IdAsignacion = AsignacionUnidad.IdAsignacion;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var asignacion = await _dbContext.AsignacionesUnidad.FindAsync(IdAsignacion);
            if (asignacion is null) return NotFound();
            _dbContext.AsignacionesUnidad.Remove(asignacion);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
