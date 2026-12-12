using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageEvento
{
    public class AltaModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public AltaModel(ObligatorioDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [BindProperty]
        public Evento Evento { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _dbContext.Eventos.Add(Evento);
            await _dbContext.SaveChangesAsync();

            return RedirectToPage("./Listar");
        }
    }
}
