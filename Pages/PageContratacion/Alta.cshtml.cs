using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Data;
using Obligatorio.Models;
using Obligatorio.Pages.Shared;

namespace Obligatorio.Pages.PageContratacion
{
    public class AltaModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public AltaModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public Contratacion Contratacion { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ValidarFechaObligatoria(nameof(Contratacion.FechaContratacion), "La fecha de contratación es obligatoria.");
            ValidarFechaObligatoria(nameof(Contratacion.FechaInicio), "La fecha de inicio es obligatoria.");
            ValidarFechaObligatoria(nameof(Contratacion.FechaFin), "La fecha de fin es obligatoria.");

            const string importeKey = "Contratacion.ImporteTotal";
            var importeInput = Request.Form[importeKey].ToString();
            ModelState.Remove(importeKey);
            ModelState.SetModelValue(importeKey, importeInput, importeInput);

            if (!DecimalInputParser.TryParse(importeInput, CultureInfo.CurrentCulture, out var importeTotal))
            {
                ModelState.AddModelError(importeKey, "Ingrese un importe válido.");
            }
            else
            {
                Contratacion.ImporteTotal = importeTotal;
                var resultados = new List<ValidationResult>();
                var contexto = new ValidationContext(Contratacion)
                {
                    MemberName = nameof(Contratacion.ImporteTotal)
                };

                if (!Validator.TryValidateProperty(importeTotal, contexto, resultados))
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

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _dbContext.Contrataciones.Add(Contratacion);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }

        private void ValidarFechaObligatoria(string propiedad, string mensaje)
        {
            var clave = $"{nameof(Contratacion)}.{propiedad}";
            var valor = Request.Form[clave].ToString();
            if (!string.IsNullOrWhiteSpace(valor))
            {
                return;
            }

            ModelState.Remove(clave);
            ModelState.SetModelValue(clave, valor, valor);
            ModelState.AddModelError(clave, mensaje);
        }
    }
}
