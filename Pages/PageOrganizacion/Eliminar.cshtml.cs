using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageOrganizacion
{
    public class EliminarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public EliminarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public int IdOrganizacion { get; set; }
        public Organizacion? Organizacion { get; private set; }
        public IList<Organizacion> Organizaciones { get; private set; } = new List<Organizacion>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id is null)
            {
                Organizaciones = await _dbContext.Organizaciones
                    .AsNoTracking()
                    .OrderBy(item => item.IdOrganizacion)
                    .ToListAsync();
                return Page();
            }

            Organizacion = await _dbContext.Organizaciones
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.IdOrganizacion == id.Value);
            if (Organizacion is null) return NotFound();
            IdOrganizacion = Organizacion.IdOrganizacion;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var organizacion = await _dbContext.Organizaciones.FindAsync(IdOrganizacion);
            if (organizacion is null) return NotFound();
            _dbContext.Organizaciones.Remove(organizacion);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
