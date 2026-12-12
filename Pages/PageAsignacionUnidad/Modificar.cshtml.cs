using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageAsignacionUnidad
{
    public class ModificarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public ModificarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public AsignacionUnidad? AsignacionUnidad { get; set; }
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

            AsignacionUnidad = await _dbContext.AsignacionesUnidad.FindAsync(id.Value);
            return AsignacionUnidad is null ? NotFound() : Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (AsignacionUnidad is null) return BadRequest();
            if (!ModelState.IsValid) return Page();

            var asignacion = await _dbContext.AsignacionesUnidad.FindAsync(AsignacionUnidad.IdAsignacion);
            if (asignacion is null) return NotFound();

            asignacion.FechaAsignacion = AsignacionUnidad.FechaAsignacion;
            asignacion.Unidad = AsignacionUnidad.Unidad;
            asignacion.SustituirUnidad = AsignacionUnidad.SustituirUnidad;
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
