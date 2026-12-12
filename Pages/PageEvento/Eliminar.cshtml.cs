using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageEvento
{
    public class EliminarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public EliminarModel(ObligatorioDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [BindProperty]
        public int IdEvento { get; set; }

        public Evento? Evento { get; private set; }

        public IList<Evento> Eventos { get; private set; } = new List<Evento>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id is null)
            {
                Eventos = await _dbContext.Eventos
                    .AsNoTracking()
                    .OrderBy(evento => evento.FechaInicio)
                    .ToListAsync();
                return Page();
            }

            Evento = await _dbContext.Eventos.FindAsync(id.Value);
            if (Evento is null)
            {
                return NotFound();
            }

            IdEvento = Evento.IdEvento;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var evento = await _dbContext.Eventos.FindAsync(IdEvento);
            if (evento is null)
            {
                return NotFound();
            }

            _dbContext.Eventos.Remove(evento);
            await _dbContext.SaveChangesAsync();

            return RedirectToPage("./Listar");
        }
    }
}
