using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageTipoEquipamiento
{
    public class ModificarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public ModificarModel(ObligatorioDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [BindProperty]
        public TipoEquipamiento TipoEquipamiento { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var tipo = await _dbContext.TipoEquipamientos.FindAsync(id);
            if (tipo is null)
            {
                return NotFound();
            }

            TipoEquipamiento = tipo;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var tipo = await _dbContext.TipoEquipamientos.FindAsync(TipoEquipamiento.IdTipo);
            if (tipo is null)
            {
                return NotFound();
            }

            tipo.Nombre = TipoEquipamiento.Nombre;
            tipo.Descripcion = TipoEquipamiento.Descripcion;
            tipo.Caracteristicas = TipoEquipamiento.Caracteristicas;
            tipo.PrecioAlquiler = TipoEquipamiento.PrecioAlquiler;
            tipo.ModalidadControl = TipoEquipamiento.ModalidadControl;
            await _dbContext.SaveChangesAsync();

            return RedirectToPage("./Listar");
        }
    }
}
