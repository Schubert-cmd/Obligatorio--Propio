using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageOrganizacion
{
    public class ModificarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public ModificarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public Organizacion? Organizacion { get; set; }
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

            Organizacion = await _dbContext.Organizaciones.FindAsync(id.Value);
            return Organizacion is null ? NotFound() : Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Organizacion is null) return BadRequest();
            if (!ModelState.IsValid) return Page();

            var organizacion = await _dbContext.Organizaciones.FindAsync(Organizacion.IdOrganizacion);
            if (organizacion is null) return NotFound();

            organizacion.NombreOrganizacion = Organizacion.NombreOrganizacion;
            organizacion.Identificacion = Organizacion.Identificacion;
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
