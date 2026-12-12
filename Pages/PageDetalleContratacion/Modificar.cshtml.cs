using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageDetalleContratacion
{
    public class ModificarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public ModificarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;
        [BindProperty] public DetalleContratacion? Detalle { get; set; }
        public IList<DetalleContratacion> Detalles { get; private set; } = new List<DetalleContratacion>();
        public IList<Contratacion> Contrataciones { get; private set; } = new List<Contratacion>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id is null)
            {
                Detalles = await _dbContext.DetallesContratacion.AsNoTracking().Include(item => item.Contratacion).OrderBy(item => item.IdDetalle).ToListAsync();
                return Page();
            }
            Detalle = await _dbContext.DetallesContratacion.FindAsync(id.Value);
            if (Detalle is null) return NotFound();
            await CargarContratacionesAsync();
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (Detalle is null) return BadRequest();
            if (!await _dbContext.Contrataciones.AnyAsync(item => item.IdContratacion == Detalle.IdContratacion))
                ModelState.AddModelError("Detalle.IdContratacion", "Seleccione una contratación válida.");
            if (!ModelState.IsValid) { await CargarContratacionesAsync(); return Page(); }
            var detalle = await _dbContext.DetallesContratacion.FindAsync(Detalle.IdDetalle);
            if (detalle is null) return NotFound();
            detalle.IdContratacion = Detalle.IdContratacion;
            detalle.Cantidad = Detalle.Cantidad;
            detalle.PrecioUnitario = Detalle.PrecioUnitario;
            detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
        private async Task CargarContratacionesAsync() => Contrataciones = await _dbContext.Contrataciones.AsNoTracking().OrderBy(item => item.IdContratacion).ToListAsync();
    }
}
