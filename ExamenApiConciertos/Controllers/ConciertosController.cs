using ExamenApiConciertos.Data;
using ExamenApiConciertos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamenApiConciertos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConciertosController : ControllerBase
    {
        private readonly ConciertosContext _context;

        public ConciertosController(ConciertosContext context)
        {
            _context = context;
        }

        [HttpGet("Categorias")]
        public async Task<ActionResult<List<Categoria>>> GetCategorias()
        {
            return await _context.Categorias.ToListAsync();
        }

        [HttpGet("Eventos")]
        public async Task<ActionResult<List<Evento>>> GetEventos()
        {
            return await _context.Eventos.ToListAsync();
        }

        [HttpGet("EventosPorCategoria/{idCategoria}")]
        public async Task<ActionResult<List<Evento>>> GetEventosPorCategoria(int idCategoria)
        {
            var eventos = await _context.Eventos
                                        .Where(e => e.IdCategoria == idCategoria)
                                        .ToListAsync();

            if (eventos == null || eventos.Count == 0)
            {
                return NotFound("No se encontraron eventos para esta categoría.");
            }

            return eventos;
        }
    }
}