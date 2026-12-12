using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageAsignacionUnidad
{
    public class AltaModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public AltaModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public AsignacionUnidad AsignacionUnidad { get; set; } = new();

        public IActionResult OnGet() => Page();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            _dbContext.AsignacionesUnidad.Add(AsignacionUnidad);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
