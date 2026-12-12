using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageDeposito
{
    public class ModificarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public ModificarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public Deposito? Deposito { get; set; }
        public IList<Deposito> Depositos { get; private set; } = new List<Deposito>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id is null)
            {
                Depositos = await _dbContext.Depositos.AsNoTracking().OrderBy(item => item.IdDeposito).ToListAsync();
                return Page();
            }
            Deposito = await _dbContext.Depositos.FindAsync(id.Value);
            return Deposito is null ? NotFound() : Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Deposito is null) return BadRequest();
            if (!ModelState.IsValid) return Page();
            var deposito = await _dbContext.Depositos.FindAsync(Deposito.IdDeposito);
            if (deposito is null) return NotFound();
            deposito.NombreEquipo = Deposito.NombreEquipo;
            deposito.Stock = Deposito.Stock;
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
