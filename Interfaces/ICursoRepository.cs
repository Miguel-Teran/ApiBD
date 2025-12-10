using API_Base_Dato.Dtos;
using API_Base_Dato.Models;
using System.Runtime.InteropServices;

namespace API_Base_Dato.Interfaces
{
    public interface ICursoRepository 
    {
        List<Curso> GetCursos();
        Curso GetCursoById(int id);
        Curso CreateCurso(CreateCursoDto dto);
        Curso UpdateCurso(UpdateCursoDto dto);
    }
}
