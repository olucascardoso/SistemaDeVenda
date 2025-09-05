using Microsoft.EntityFrameworkCore;
using SistemaDeVenda.Data;
using SistemaDeVenda.Model;
using SistemaDeVenda.Repositorios.Interface;

namespace SistemaDeVenda.Repositorios
{
    public class PedidosRepositorio : IPedidosRepositorio
    {
        private readonly SistemaDeVendaDbContext _dbContext;

        public PedidosRepositorio(SistemaDeVendaDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PedidosModel> Adicionar(PedidosModel pedido)
        {
            await _dbContext.Pedidos.AddAsync(pedido);
            await _dbContext.SaveChangesAsync();

            return pedido;
        }

        public async Task<bool> Apagar(int id)
        {
            PedidosModel pedidoPorId = await BuscarPorId(id);

            if (pedidoPorId == null)
            {
                throw new Exception("Categoria não encontrada");
            }

            _dbContext.Pedidos.Remove(pedidoPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<PedidosModel> Atualizar(PedidosModel pedido, int id)
        {
            PedidosModel pedidoPorId = await BuscarPorId(id);

            if (pedidoPorId == null)
            {
                throw new Exception($"Tarefa do Id: {id} não encontrada.");
            }

            pedidoPorId.Status = pedido.Status;
            pedidoPorId.UsuarioId = pedido.UsuarioId;
            pedidoPorId.EnderecoEntrega = pedido.EnderecoEntrega;
            pedidoPorId.MetodoPagamento = pedido.MetodoPagamento;

            _dbContext.Pedidos.Update(pedido);
            await _dbContext.SaveChangesAsync();

            return pedidoPorId;
        }

        public async Task<PedidosModel> BuscarPorId(int id)
        {
            return await _dbContext.Pedidos
                //.Include(x => x.Usuario)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<PedidosModel>> BuscarTodosPedidos()
        {
            return await _dbContext.Pedidos
               //.Include(x => x.Usuario)
               .ToListAsync();
        }

        Task<PedidosModel> IPedidosRepositorio.Adicionar(PedidosModel pedido)
        {
            throw new NotImplementedException();
        }

        Task<bool> IPedidosRepositorio.Apagar(int id)
        {
            throw new NotImplementedException();
        }

        Task<PedidosModel> IPedidosRepositorio.Atualizar(PedidosModel pedido, int id)
        {
            throw new NotImplementedException();
        }

        Task<PedidosModel> IPedidosRepositorio.BuscarPorId(int id)
        {
            throw new NotImplementedException();
        }

        Task<List<PedidosModel>> IPedidosRepositorio.BuscarTodosPedidos()
        {
            throw new NotImplementedException();
        }

        Task<List<PedidosModel>> IPedidosRepositorio.BuscarTodosPedidosModel()
        {
            throw new NotImplementedException();
        }
    }

}
