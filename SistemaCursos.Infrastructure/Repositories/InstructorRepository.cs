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
    public class InstructorRepository : IInstructorRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public InstructorRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Instructor>> MostrarInstructores()
        {
            using var connection = _connectionFactory.CrearConexion();

            return await connection.QueryAsync<Instructor>(
                "sp_MostrarInstructores",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task CrearInstructor(Instructor instructor)
        {
            using var connection = _connectionFactory.CrearConexion();

            var parameters = new DynamicParameters();
            parameters.Add("@NombreInstructor", instructor.NombreInstructor);
            parameters.Add("@Correo", instructor.Correo);

            await connection.ExecuteAsync(
                "sp_CrearInstructor",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task EliminarInstructor(int idInstructor)
        {
            using var connection = _connectionFactory.CrearConexion();

            var parameters = new DynamicParameters();
            parameters.Add("@IdInstructor", idInstructor);

            await connection.ExecuteAsync(
                "sp_EliminarInstructor",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }
    }
}