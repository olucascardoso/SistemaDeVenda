using SistemaDeVenda.Model;

namespace SistemaDeVenda.Repositorios.Interface
{
    public interface IPedidosRepositorio
    {
        Task<List<PedidosModel>> BuscarTodosPedidosModel();
        Task<PedidosModel> BuscarPorId(int id);
        Task<PedidosModel> Adicionar(PedidosModel pedido);
        Task<PedidosModel> Atualizar(PedidosModel pedido, int id);
        Task<bool> Apagar(int id);
        Task<List<PedidosModel>> BuscarTodosPedidos();
    }
}
