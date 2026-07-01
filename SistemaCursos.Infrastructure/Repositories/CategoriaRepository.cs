using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using SistemaCursos.Application.Interfaces;
using SistemaCursos.Domain.Entities;
using SistemaCursos.Infrastructure.Data;
using System.Data;




namespace SistemaCursos.Infrastructure.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public CategoriaRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Categoria>> MostrarCategorias()
        {
            using var connection = _connectionFactory.CrearConexion();

            return await connection.QueryAsync<Categoria>(
                "sp_MostrarCategorias",
                commandType: CommandType.StoredProcedure
                );
        
    }
        public async Task CrearCategoria(Categoria categoria)
        {
            using var connection = _connectionFactory.CrearConexion();

            var parameters = new DynamicParameters();
            parameters.Add("@NombreCategoria", categoria.NombreCategoria);
            parameters.Add("@Descripcion", categoria.Descripcion);

            await connection.ExecuteAsync(
                "sp_CrearCategoria",
                parameters,
                commandType: CommandType.StoredProcedure
                );
      }
        public async Task EliminarCategoria( int idCategoria)
        {
            using var connection = _connectionFactory.CrearConexion();

            var parameters = new DynamicParameters();
            parameters.Add("@IdCategoria", idCategoria);

            await connection.ExecuteAsync(
                "sp_EliminarCategoria",
                parameters,
                commandType: CommandType.StoredProcedure
                );
        }
    }
}