using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageDetalleContratacion
{
    public class AltaModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public AltaModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;
        [BindProperty] public DetalleContratacion Detalle { get; set; } = new();
        public IList<Contratacion> Contrataciones { get; private set; } = new List<Contratacion>();
        public async Task OnGetAsync() => await CargarContratacionesAsync();
        public async Task<IActionResult> OnPostAsync()
        {
            Detalle.Subtotal = Detalle.Cantidad * Detalle.PrecioUnitario;
            const string subtotalKey = "Detalle.Subtotal";
            ModelState.Remove(subtotalKey);

            var subtotalValidationResults = new List<ValidationResult>();
            var subtotalValidationContext = new ValidationContext(Detalle)
            {
                MemberName = nameof(Detalle.Subtotal)
            };
            Validator.TryValidateProperty(Detalle.Subtotal, subtotalValidationContext, subtotalValidationResults);
            foreach (var validationResult in subtotalValidationResults)
            {
                ModelState.AddModelError(subtotalKey, validationResult.ErrorMessage ?? "El subtotal no es válido.");
            }

            if (!await _dbContext.Contrataciones.AnyAsync(item => item.IdContratacion == Detalle.IdContratacion))
                ModelState.AddModelError("Detalle.IdContratacion", "Seleccione una contratación válida.");
            if (!ModelState.IsValid) { await CargarContratacionesAsync(); return Page(); }
            _dbContext.DetallesContratacion.Add(Detalle);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
        private async Task CargarContratacionesAsync() => Contrataciones = await _dbContext.Contrataciones.AsNoTracking().OrderBy(item => item.IdContratacion).ToListAsync();
    }
}
