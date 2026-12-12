using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageEvento
{
    public class ListarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public ListarModel(ObligatorioDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IList<Evento> Eventos { get; private set; } = new List<Evento>();

        public async Task OnGetAsync()
        {
            Eventos = await _dbContext.Eventos
                .AsNoTracking()
                .OrderBy(evento => evento.FechaInicio)
                .ToListAsync();
        }
    }
}
