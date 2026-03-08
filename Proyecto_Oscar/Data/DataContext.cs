using Microsoft.EntityFrameworkCore;
using Proyecto_Oscar.Models;

namespace Proyecto_Oscar.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) 
        {

        }
        public DbSet<TareaEntity> Tareas { get; set; }
    }
}
