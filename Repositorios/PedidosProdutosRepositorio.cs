using Microsoft.EntityFrameworkCore;
using SistemaDeVenda.Data;
using SistemaDeVenda.Model;
using SistemaDeVenda.Repositorios.Interface;

namespace SistemaDeVenda.Repositorios
{
    public class PedidosProdutosRepositorio : IPedidosprodutosRepositorio
    {
        private readonly SistemaDeVendaDbContext _dbContext;

        public PedidosProdutosRepositorio(SistemaDeVendaDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PedidosProdutosModel> Adicionar(PedidosProdutosModel pedidosProdutos)
        {
            await _dbContext.PedidosProdutos.AddAsync(pedidosProdutos);
            await _dbContext.SaveChangesAsync();

            return pedidosProdutos;
        }

        public Task<PedidosProdutosRepositorio> Adicionar(PedidosProdutosRepositorio pedidosProduto)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Apagar(int id)
        {
            PedidosProdutosModel pedidosProdutosPorId = await BuscarPorId(id);

            if (pedidosProdutosPorId == null)
            {
                throw new Exception("Categoria não encontrada");
            }

            _dbContext.PedidosProdutos.Remove(pedidosProdutosPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<PedidosProdutosModel> Atualizar(PedidosProdutosModel pedidosProdutos, int id)
        {
            PedidosProdutosModel pedidosProdutosPorId = await BuscarPorId(id);

            if (pedidosProdutosPorId == null)
            {
                throw new Exception($"Tarefa do Id: {id} não encontrada.");
            }

            pedidosProdutosPorId.PrecoUnitario = pedidosProdutos.PrecoUnitario;
            pedidosProdutosPorId.Quantidade = pedidosProdutos.Quantidade;
            pedidosProdutosPorId.PedidoId = pedidosProdutos.PedidoId;
            pedidosProdutosPorId.ProdutoId = pedidosProdutos.ProdutoId;

            _dbContext.PedidosProdutos.Update(pedidosProdutos);
            await _dbContext.SaveChangesAsync();

            return pedidosProdutosPorId;
        }

        public Task<PedidosProdutosRepositorio> Atualizar(PedidosProdutosRepositorio pedidosProduto, int id)
        {
            throw new NotImplementedException();
        }

        public async Task<PedidosProdutosModel> BuscarPorId(int id)
        {
            return await _dbContext.PedidosProdutos
                //.Include(x => x.Usuario)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<PedidosProdutosModel>> BuscarTodosPedidosProdutos()
        {
            return await _dbContext.PedidosProdutos
               //.Include(x => x.Usuario)
               .ToListAsync();
        }
    }

}

