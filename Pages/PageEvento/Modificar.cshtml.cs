using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;
using Obligatorio.Models;

namespace Obligatorio.Pages.PageEvento
{
    public class ModificarModel : PageModel
    {
        private readonly ObligatorioDbContext _dbContext;

        public ModificarModel(ObligatorioDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [BindProperty]
        public Evento? Evento { get; set; }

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

            var evento = await _dbContext.Eventos.FindAsync(id.Value);
            if (evento is null)
            {
                return NotFound();
            }

            Evento = evento;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Evento is null)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var evento = await _dbContext.Eventos.FindAsync(Evento.IdEvento);
            if (evento is null)
            {
                return NotFound();
            }

            evento.Nombre = Evento.Nombre;
            evento.Ubicacion = Evento.Ubicacion;
            evento.FechaInicio = Evento.FechaInicio;
            evento.FechaFin = Evento.FechaFin;
            evento.CantidadAsistentes = Evento.CantidadAsistentes;
            await _dbContext.SaveChangesAsync();

            return RedirectToPage("./Listar");
        }
    }
}
