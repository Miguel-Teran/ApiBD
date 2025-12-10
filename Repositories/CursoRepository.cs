using API_Base_Dato.Dtos;
using API_Base_Dato.Interfaces;
using API_Base_Dato.Models;
using Npgsql;

namespace API_Base_Dato.Repositories
{
    public class CursoRepository : ICursoRepository
    {
        private readonly PostgresSqlConfiguration _sqlConfiguration;

        public CursoRepository(PostgresSqlConfiguration sqlConfiguration)
            => _sqlConfiguration = sqlConfiguration;

        private string GetConnection()
            => _sqlConfiguration.GetConnetion();

        public Curso CreateCurso(CreateCursoDto dto)
        {
            throw new NotImplementedException();
        }

        public Curso GetCursoById(int id)
        {
            throw new NotImplementedException();
        }

        public List<Curso> GetCursos()
        {
            string query = "SELECT * FROM FUN_GET_CURSOS()";
            List<Curso> cursos = [];

            using (var cn = new NpgsqlConnection(GetConnection()))
            {
                cn.Open();

                var cmd = new NpgsqlCommand(query, cn);

                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        cursos.Add(
                            new Curso
                            {
                                IdCurso = rd.GetInt32(rd.GetOrdinal("idcurso")),
                                Nombre = rd.GetString(rd.GetOrdinal("nombre")),
                                CupoMaximo = rd.GetInt32(rd.GetOrdinal("cupomaximo")),
                                Inscriptos = rd.GetInt32(rd.GetOrdinal("inscritos"))
                            }
                            );
                    }
                }
            }
            return cursos;
        }

        public Curso UpdateCurso(UpdateCursoDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
