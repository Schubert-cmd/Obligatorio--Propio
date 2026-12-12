using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageDeposito
{
    public class EliminarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public EliminarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;

        [BindProperty]
        public int IdDeposito { get; set; }
        public Deposito? Deposito { get; private set; }
        public IList<Deposito> Depositos { get; private set; } = new List<Deposito>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id is null)
            {
                Depositos = await _dbContext.Depositos.AsNoTracking().OrderBy(item => item.IdDeposito).ToListAsync();
                return Page();
            }
            Deposito = await _dbContext.Depositos.AsNoTracking().FirstOrDefaultAsync(item => item.IdDeposito == id.Value);
            if (Deposito is null) return NotFound();
            IdDeposito = Deposito.IdDeposito;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var deposito = await _dbContext.Depositos.FindAsync(IdDeposito);
            if (deposito is null) return NotFound();
            if (await _dbContext.Devoluciones.AnyAsync(item => item.IdDeposito == IdDeposito))
            {
                ModelState.AddModelError(string.Empty, "No se puede eliminar el depósito porque tiene devoluciones registradas.");
                Deposito = await _dbContext.Depositos.AsNoTracking().FirstOrDefaultAsync(item => item.IdDeposito == IdDeposito);
                return Page();
            }
            _dbContext.Depositos.Remove(deposito);
            await _dbContext.SaveChangesAsync();
            return RedirectToPage("./Listar");
        }
    }
}
