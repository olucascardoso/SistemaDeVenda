using Microsoft.EntityFrameworkCore;
using SistemaDeVenda.Data;
using SistemaDeVenda.Model;
using SistemaDeVenda.Repositorios.Interface;

namespace SistemaDeVenda.Repositorios
{
    public class CategoriaRepositorio : ICategoriasRepositorio
    {
        private readonly SistemaDeVendaDbContext _dbContext;

        public CategoriaRepositorio(SistemaDeVendaDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<CategoriasModel> Adicionar(CategoriasModel categoria)
        {
            await _dbContext.Categorias.AddAsync(categoria);
            await _dbContext.SaveChangesAsync();

            return categoria;
        }

        public async Task<bool> Apagar(int id)
        {
            CategoriasModel categoriaPorId = await BuscarPorId(id);

            if (categoriaPorId == null)
            {
                throw new Exception("Categoria não encontrada");
            }

            _dbContext.Categorias.Remove(categoriaPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<CategoriasModel> Atualizar(CategoriasModel categoria, int id)
        {
            CategoriasModel categoriaPorId = await BuscarPorId(id);

            if (categoriaPorId == null)
            {
                throw new Exception($"Tarefa do Id: {id} não encontrada.");
            }

            categoriaPorId.Nome = categoria.Nome;
            categoriaPorId.Status = categoria.Status;
            //categoriaPorId.UsuarioId = categoria.UsuarioId;

            _dbContext.Categorias.Update(categoria);
            await _dbContext.SaveChangesAsync();

            return categoriaPorId;
        }

        public async Task<CategoriasModel> BuscarPorId(int id)
        {
            return await _dbContext.Categorias
                //.Include(x => x.Usuario)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<CategoriasModel>> BuscarTodasCategorias()
        {
            return await _dbContext.Categorias
               //.Include(x => x.Usuario)
               .ToListAsync();
        }
    }

}
