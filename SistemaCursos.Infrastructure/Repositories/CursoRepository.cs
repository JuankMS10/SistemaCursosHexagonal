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
    public class CursoRepository : ICursoRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public CursoRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Curso>> MostrarCursos()
        {
            using var connection = _connectionFactory.CrearConexion();

            return await connection.QueryAsync<Curso>(
                "sp_MostrarCursos",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task CrearCurso(Curso curso)
        {
            using var connection = _connectionFactory.CrearConexion();

            var parameters = new DynamicParameters();
            parameters.Add("@NombreCurso", curso.NombreCurso);
            parameters.Add("@Descripcion", curso.Descripcion);
            parameters.Add("@DuracionHoras", curso.DuracionHoras);
            parameters.Add("@IdCategoria", curso.IdCategoria);
            parameters.Add("@IdInstructor", curso.IdInstructor);

            await connection.ExecuteAsync(
                "sp_CrearCurso",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task EliminarCurso(int idCurso)
        {
            using var connection = _connectionFactory.CrearConexion();

            var parameters = new DynamicParameters();
            parameters.Add("@IdCurso", idCurso);

            await connection.ExecuteAsync(
                "sp_EliminarCurso",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }
    }
}