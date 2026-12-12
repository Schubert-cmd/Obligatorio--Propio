using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageTipoEquipamiento
{
    public class EliminarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public EliminarModel(ObligatorioDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [BindProperty]
        public int IdTipo { get; set; }

        public TipoEquipamiento? TipoEquipamiento { get; private set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            TipoEquipamiento = await _dbContext.TipoEquipamientos.FindAsync(id);
            if (TipoEquipamiento is null)
            {
                return NotFound();
            }

            IdTipo = TipoEquipamiento.IdTipo;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var tipo = await _dbContext.TipoEquipamientos.FindAsync(IdTipo);
            if (tipo is null)
            {
                return NotFound();
            }

            _dbContext.TipoEquipamientos.Remove(tipo);
            await _dbContext.SaveChangesAsync();

            return RedirectToPage("./Listar");
        }
    }
}
