using Microsoft.EntityFrameworkCore;
using SistemaDeVenda.Data;
using SistemaDeVenda.Model;
using SistemaDeVenda.Repositorios.Interface;

namespace SistemaDeVenda.Repositorios
{
    public class ProdutosRepositorio : IProdutosRepositorio
    {
        private readonly SistemaDeVendaDbContext _dbContext;

        public ProdutosRepositorio(SistemaDeVendaDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ProdutosModel> Adicionar(ProdutosModel produto)
        {
            await _dbContext.Produtos.AddAsync(produto);
            await _dbContext.SaveChangesAsync();

            return produto;
        }

        public async Task<bool> Apagar(int id)
        {
            ProdutosModel produtoPorId = await BuscarPorId(id);

            if (produtoPorId == null)
            {
                throw new Exception("Categoria não encontrada");
            }

            _dbContext.Produtos.Remove(produtoPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<ProdutosModel> Atualizar(ProdutosModel produto, int id)
        {
            ProdutosModel produtoPorId = await BuscarPorId(id);

            if (produtoPorId == null)
            {
                throw new Exception($"Tarefa do Id: {id} não encontrada.");
            }

            produtoPorId.Nome = produto.Nome;
            produtoPorId.Descricao = produto.Descricao;
            produtoPorId.PrecoUnitario = produto.PrecoUnitario;
            produtoPorId.Descricao = produto.Descricao;
            //produtoPorId.UsuarioId = produto.UsuarioId;


            _dbContext.Produtos.Update(produto);
            await _dbContext.SaveChangesAsync();

            return produtoPorId;
        }

        public async Task<ProdutosModel> BuscarPorId(int id)
        {
            return await _dbContext.Produtos
                //.Include(x => x.Usuario)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<ProdutosModel>> BuscarTodasProdutos()
        {
            return await _dbContext.Produtos
               //.Include(x => x.Usuario)
               .ToListAsync();
        }

        Task<ProdutosModel> IProdutosRepositorio.Adicionar(ProdutosModel produto)
        {
            throw new NotImplementedException();
        }

        Task<bool> IProdutosRepositorio.Apagar(int id)
        {
            throw new NotImplementedException();
        }

        Task<ProdutosModel> IProdutosRepositorio.Atualizar(ProdutosModel produto, int id)
        {
            throw new NotImplementedException();
        }

        Task<ProdutosModel> IProdutosRepositorio.BuscarPorId(int id)
        {
            throw new NotImplementedException();
        }

        Task<List<ProdutosModel>> IProdutosRepositorio.BuscarTodosProdutos()
        {
            throw new NotImplementedException();
        }
    }

}
