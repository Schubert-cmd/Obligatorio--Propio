using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageEmpresa
{
    public class ModificarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public ModificarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public Empresa? Empresa { get; set; }
        public IList<Empresa> Empresas { get; private set; } = new List<Empresa>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id is null)
            {
                Empresas = await _dbContext.Empresas
                    .AsNoTracking()
                    .OrderBy(item => item.IdEmpresa)
                    .ToListAsync();
                return Page();
            }

            Empresa = await _dbContext.Empresas.FindAsync(id.Value);
            return Empresa is null ? NotFound() : Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Empresa is null) return BadRequest();
            if (!ModelState.IsValid) return Page();

            var empresa = await _dbContext.Empresas.FindAsync(Empresa.IdEmpresa);
            if (empresa is null) return NotFound();

            empresa.RazonSocial = Empresa.RazonSocial;
            empresa.RUT = Empresa.RUT;
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
