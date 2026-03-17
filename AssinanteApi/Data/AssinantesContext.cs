using AssinanteApi.Domain.Models;
using AssinanteApi.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace AssinanteApi.Data
{
    public class AssinantesContext : DbContext
    {
        public AssinantesContext(DbContextOptions<AssinantesContext> options) : base(options) { }
        public DbSet<Assinantes> Assinantes => Set<Assinantes>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Assinantes>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.NomeCompleto).IsRequired().HasMaxLength(200);
                e.Property(x => x.Email).IsRequired().HasMaxLength(200);
                e.HasIndex(x => x.Email).IsUnique();
                e.Property(x => x.ValorMensalAssinatura).HasPrecision(18, 2);
                e.Ignore(x => x.TempoAssinaturaEmMeses); 
            });
        }
    }
}
