using API_Base_Dato.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace API_Base_Dato.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursoController : ControllerBase
    {
        private readonly ICursoRepository _repository;

        public CursoController(ICursoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("ObtenerCursos")]
        public IActionResult GetCursos()
        {
            var cursos = _repository.GetCursos();
            return Ok (cursos);
        }
    }
}
