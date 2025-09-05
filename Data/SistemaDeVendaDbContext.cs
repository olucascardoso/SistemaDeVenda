using Microsoft.EntityFrameworkCore;
using SistemaDeVenda.Data.Map;
using SistemaDeVenda.Model;

namespace SistemaDeVenda.Data
{
    public class SistemaDeVendaDbContext : DbContext
    {
        public SistemaDeVendaDbContext(DbContextOptions<SistemaDeVendaDbContext> options)
        : base(options)
        {
        }

        public DbSet<UsuarioModel> Usuarios { get; set; }
        public DbSet<CategoriasModel> Categorias { get; set; }
        public DbSet<ProdutosModel> Produtos { get; set; }
        public DbSet<PedidosProdutosModel> PedidosProdutos { get; set; }
        public DbSet<PedidosModel> Pedidos { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsuarioMap());
            modelBuilder.ApplyConfiguration(new CategoriasMap());
            modelBuilder.ApplyConfiguration(new ProdutosMap());
            modelBuilder.ApplyConfiguration(new PedidosMap());
            modelBuilder.ApplyConfiguration(new PedidosProdutosMap());
            base.OnModelCreating(modelBuilder);
        }
    }
}
