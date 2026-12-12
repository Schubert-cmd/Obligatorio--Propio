using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageContratacion
{
    public class EliminarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public EliminarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public int IdContratacion { get; set; }

        public Contratacion? Contratacion { get; private set; }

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

            Contratacion = await _dbContext.Contrataciones
                .AsNoTracking()
                .Include(contratacion => contratacion.Pagos)
                .Include(contratacion => contratacion.CargosAdicionales)
                .FirstOrDefaultAsync(contratacion => contratacion.IdContratacion == id.Value);
            if (Contratacion is null)
            {
                return NotFound();
            }

            IdContratacion = Contratacion.IdContratacion;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var contratacion = await _dbContext.Contrataciones.FindAsync(IdContratacion);
            if (contratacion is null)
            {
                return NotFound();
            }

            _dbContext.Contrataciones.Remove(contratacion);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
