using Microsoft.EntityFrameworkCore;

namespace desafio1709.models.Context
{
    public class AgendaContex:DbContext 
    {
        public AgendaContex(DbContextOptions<AgendaContex> options) 
        : base(options) { }
        
            public DbSet<Contato> Contatos { get; set; }
        
    }
}