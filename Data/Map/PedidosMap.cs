using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SistemaDeVenda.Model;

namespace SistemaDeVenda.Data.Map
{
    public class PedidosMap : IEntityTypeConfiguration<PedidosModel>
    {
        public void Configure(EntityTypeBuilder<PedidosModel> builder)
        {
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.UsuarioId);
            builder.Property(x => x.Status).IsRequired();
            builder.Property(x => x.MetodoPagamento).IsRequired().HasMaxLength(255);
            builder.Property(x => x.EnderecoEntrega).IsRequired().HasMaxLength(500);

        }
    }
}