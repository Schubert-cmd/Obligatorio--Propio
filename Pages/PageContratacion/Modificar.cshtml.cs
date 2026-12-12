using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageContratacion
{
    public class ModificarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public ModificarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public Contratacion? Contratacion { get; set; }

        public IList<Contratacion> Contrataciones { get; private set; } = new List<Contratacion>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id is null)
            {
                Contrataciones = await _dbContext.Contrataciones
                    .AsNoTracking()
                    .OrderByDescending(contratacion => contratacion.FechaContratacion)
                    .ToListAsync();
                return Page();
            }

            Contratacion = await _dbContext.Contrataciones.FindAsync(id.Value);
            return Contratacion is null ? NotFound() : Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Contratacion is null)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var contratacion = await _dbContext.Contrataciones.FindAsync(Contratacion.IdContratacion);
            if (contratacion is null)
            {
                return NotFound();
            }

            contratacion.FechaContratacion = Contratacion.FechaContratacion;
            contratacion.FechaInicio = Contratacion.FechaInicio;
            contratacion.FechaFin = Contratacion.FechaFin;
            contratacion.ImporteTotal = Contratacion.ImporteTotal;
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
