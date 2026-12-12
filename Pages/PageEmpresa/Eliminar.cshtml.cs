using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageEmpresa
{
    public class EliminarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public EliminarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public int IdEmpresa { get; set; }
        public Empresa? Empresa { get; private set; }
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

            Empresa = await _dbContext.Empresas
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.IdEmpresa == id.Value);
            if (Empresa is null) return NotFound();
            IdEmpresa = Empresa.IdEmpresa;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var empresa = await _dbContext.Empresas.FindAsync(IdEmpresa);
            if (empresa is null) return NotFound();
            _dbContext.Empresas.Remove(empresa);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
