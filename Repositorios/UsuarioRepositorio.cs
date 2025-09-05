using Microsoft.EntityFrameworkCore;
using SistemaDeVenda.Data;
using SistemaDeVenda.Model;
using SistemaDeVenda.Repositorios.Interface;

namespace SistemaDeVenda.Repositorios
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly SistemaDeVendaDbContext _dbContext;

        public UsuarioRepositorio(SistemaDeVendaDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<UsuarioModel> Adicionar(UsuarioModel usuario)
        {
            await _dbContext.Usuarios.AddAsync(usuario);
            await _dbContext.SaveChangesAsync();

            return usuario;
        }

        public async Task<bool> Apagar(int id)
        {
            UsuarioModel usuarioPorId = await BuscarPorId(id);

            if (usuarioPorId == null)
            {
                throw new Exception("Categoria não encontrada");
            }

            _dbContext.Usuarios.Remove(usuarioPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<UsuarioModel> Atualizar(UsuarioModel usuario, int id)
        {
            UsuarioModel usuarioPorId = await BuscarPorId(id);

            if (usuarioPorId == null)
            {
                throw new Exception($"Tarefa do Id: {id} não encontrada.");
            }


            usuarioPorId.Nome = usuario.Nome;
            usuarioPorId.DataNascimento = usuario.DataNascimento;

            _dbContext.Usuarios.Update(usuario);
            await _dbContext.SaveChangesAsync();

            return usuarioPorId;
        }

        public async Task<UsuarioModel> BuscarPorId(int id)
        {
            return await _dbContext.Usuarios
                //.Include(x => x.Usuario)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<UsuarioModel>> BuscarTodosUsuarios()
        {
            return await _dbContext.Usuarios
               //.Include(x => x.Usuario)
               .ToListAsync();
        }
    }

}
