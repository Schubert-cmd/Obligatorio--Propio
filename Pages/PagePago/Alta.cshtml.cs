using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;
using Obligatorio.Pages.Shared;

namespace Obligatorio.Pages.PagePago
{
    public class AltaModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public AltaModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public Pago Pago { get; set; } = new();

        public IList<Contratacion> Contrataciones { get; private set; } = new List<Contratacion>();

        public async Task OnGetAsync() => await CargarContratacionesAsync();

        public async Task<IActionResult> OnPostAsync()
        {
            const string importeKey = "Pago.Importe";
            var importeInput = Request.Form[importeKey].ToString();
            ModelState.Remove(importeKey);
            ModelState.SetModelValue(importeKey, importeInput, importeInput);
            ModelState.Remove("Pago.Contratacion");

            if (!DecimalInputParser.TryParse(importeInput, CultureInfo.CurrentCulture, out var importe))
            {
                ModelState.AddModelError(importeKey, "Ingrese un importe válido.");
            }
            else
            {
                Pago.Importe = importe;
                var resultados = new List<ValidationResult>();
                var contexto = new ValidationContext(Pago)
                {
                    MemberName = nameof(Pago.Importe)
                };

                if (!Validator.TryValidateProperty(importe, contexto, resultados))
                {
                    foreach (var resultado in resultados)
                    {
                        ModelState.AddModelError(importeKey, resultado.ErrorMessage ?? "El importe no es válido.");
                    }
                }
                else
                {
                    ModelState.MarkFieldValid(importeKey);
                }
            }

            if (!await _dbContext.Contrataciones.AnyAsync(item => item.IdContratacion == Pago.IdContratacion))
            {
                ModelState.AddModelError("Pago.IdContratacion", "Seleccione una contratación válida.");
            }

            if (!ModelState.IsValid)
            {
                await CargarContratacionesAsync();
                return Page();
            }

            _dbContext.Pagos.Add(Pago);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }

        private async Task CargarContratacionesAsync()
        {
            Contrataciones = await _dbContext.Contrataciones
                .AsNoTracking()
                .OrderBy(item => item.IdContratacion)
                .ToListAsync();
        }
    }
}
