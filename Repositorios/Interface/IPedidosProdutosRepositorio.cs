using SistemaDeVenda.Model;

namespace SistemaDeVenda.Repositorios.Interface
{
    public interface IPedidosprodutosRepositorio
    {
        Task<List<PedidosProdutosModel>> BuscarTodosPedidosProdutos();
        Task<PedidosProdutosModel> BuscarPorId(int id);
        Task<PedidosProdutosModel> Adicionar(PedidosProdutosModel pedidosProduto);
        Task<PedidosProdutosModel> Atualizar(PedidosProdutosModel pedidosProduto, int id);
        Task<bool> Apagar(int id);
    }
}
