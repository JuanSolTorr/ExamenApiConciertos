using ExamenApiConciertos.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamenApiConciertos.Data
{
    public class ConciertosContext: DbContext
    {
        public ConciertosContext(DbContextOptions<ConciertosContext> options) : base(options){}
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
    }
}
