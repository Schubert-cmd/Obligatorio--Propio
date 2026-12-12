using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Data;
using Obligatorio.Models;
using Obligatorio.Pages.Shared;

namespace Obligatorio.Pages.PageTipoEquipamiento
{
    public class AltaModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public AltaModel(ObligatorioDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [BindProperty]
        public TipoEquipamiento TipoEquipamiento { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            const string precioKey = "TipoEquipamiento.PrecioAlquiler";
            var precioInput = Request.Form[precioKey].ToString();
            ModelState.Remove(precioKey);
            ModelState.SetModelValue(precioKey, precioInput, precioInput);

            if (!DecimalInputParser.TryParse(precioInput, CultureInfo.CurrentCulture, out var precioAlquiler))
            {
                ModelState.AddModelError(precioKey, "Ingrese un precio válido.");
            }
            else
            {
                TipoEquipamiento.PrecioAlquiler = precioAlquiler;
                var resultados = new List<ValidationResult>();
                var contexto = new ValidationContext(TipoEquipamiento)
                {
                    MemberName = nameof(TipoEquipamiento.PrecioAlquiler)
                };

                if (!Validator.TryValidateProperty(precioAlquiler, contexto, resultados))
                {
                    foreach (var resultado in resultados)
                    {
                        ModelState.AddModelError(precioKey, resultado.ErrorMessage ?? "El precio no es válido.");
                    }
                }
                else
                {
                    ModelState.MarkFieldValid(precioKey);
                }
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _dbContext.TipoEquipamientos.Add(TipoEquipamiento);
            await _dbContext.SaveChangesAsync();

            return RedirectToPage("./Listar");
        }
    }
}
