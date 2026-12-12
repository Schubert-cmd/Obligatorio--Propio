using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageDeposito
{
    public class ListarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;
        public ListarModel(ObligatorioDbContext dbContext) => _dbContext = dbContext;
        public IList<Deposito> Depositos { get; private set; } = new List<Deposito>();

        public async Task OnGetAsync()
        {
            Depositos = await _dbContext.Depositos.AsNoTracking().OrderBy(item => item.IdDeposito).ToListAsync();
        }
    }
}
