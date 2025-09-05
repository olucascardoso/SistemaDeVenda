using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaDeVenda.Model;
using SistemaDeVenda.Repositorios.Interface;

namespace SistemaDeVenda.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosProdutosController : ControllerBase
    {
        private readonly IPedidosprodutosRepositorio _pedidosProdutosRepositorio;

        public PedidosProdutosController(IPedidosprodutosRepositorio pedidosProdutosRepositorio)
        {
            _pedidosProdutosRepositorio = pedidosProdutosRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<PedidosProdutosModel>>> BuscarTodosPedidosProdutos()
        {
            List<PedidosProdutosModel> pedidosProdutos = await _pedidosProdutosRepositorio.BuscarTodosPedidosProdutos();
            return Ok(pedidosProdutos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PedidosProdutosModel>> BuscarPorId(int id)
        {
            PedidosProdutosModel pedidoProduto = await _pedidosProdutosRepositorio.BuscarPorId(id);
            return Ok(pedidoProduto);
        }

        [HttpPost]
        public async Task<ActionResult<PedidosProdutosModel>> Adicionar([FromBody] PedidosProdutosModel pedidoProdutoModel)
        {
            PedidosProdutosModel pedidoProduto = await _pedidosProdutosRepositorio.Adicionar(pedidoProdutoModel);
            return Ok(pedidoProduto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PedidosProdutosModel>> Atualizar(int id, [FromBody] PedidosProdutosModel pedidoProdutoModel)
        {
            pedidoProdutoModel.Id = id;
            PedidosProdutosModel pedidoProduto = await _pedidosProdutosRepositorio.Atualizar(pedidoProdutoModel, id);
            return Ok(pedidoProduto);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<PedidosProdutosModel>> Apagar(int id)
        {
            bool apagado = await _pedidosProdutosRepositorio.Apagar(id);
            return Ok(apagado);
        }
    }
}
