using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageDevolucion
{
    public class AltaModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public AltaModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;
        [BindProperty] public Devolucion Devolucion { get; set; } = new();
        [BindProperty, Required(ErrorMessage = "Seleccione un depósito."), Range(1, int.MaxValue, ErrorMessage = "Seleccione un depósito válido."), Display(Name = "Depósito")]
        public int? DepositoId { get; set; }
        public IList<SelectListItem> Depositos { get; private set; } = new List<SelectListItem>();

        public async Task OnGetAsync() => await CargarDepositosAsync();

        public async Task<IActionResult> OnPostAsync()
        {
            Devolucion.IdDeposito = DepositoId ?? 0;
            ModelState.Clear();
            _dbContext.Devoluciones.Add(Devolucion);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("Listar");
        }

        private async Task CargarDepositosAsync()
        {
            Depositos = await _dbContext.Depositos
                .AsNoTracking()
                .OrderBy(item => item.NombreEquipo)
                .Select(item => new SelectListItem(item.NombreEquipo, item.IdDeposito.ToString()))
                .ToListAsync();
        }
    }
}
