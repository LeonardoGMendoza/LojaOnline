using LojaOnline.Domain.Entities;
using LojaOnline.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace LojaOnline.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Produto> Produtos { get; set; }
        public DbSet<ProdutoEletronico> ProdutosEletronicos { get; set; }
        public DbSet<ProdutoVestuario> ProdutosVestuario { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Venda> Vendas { get; set; }
        public DbSet<ItemVenda> ItensVenda { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            modelBuilder.Entity<Produto>()
                .HasDiscriminator(p => p.Tipo)
                .HasValue<ProdutoEletronico>(TipoProduto.Eletronico)
                .HasValue<ProdutoVestuario>(TipoProduto.Vestuario);

            base.OnModelCreating(modelBuilder);
        }
    }
}