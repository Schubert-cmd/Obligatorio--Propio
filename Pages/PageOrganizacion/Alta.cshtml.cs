using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageOrganizacion
{
    public class AltaModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public AltaModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public Organizacion Organizacion { get; set; } = new();

        public IActionResult OnGet() => Page();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            _dbContext.Organizaciones.Add(Organizacion);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
