using Microsoft.AspNetCore.Mvc;
using LAB5_Albieri.DTOs.Estudiante;
using LAB5_Albieri.Services;
using Microsoft.AspNetCore.Authorization;

namespace Lab06_Avilcape.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EstudianteController : ControllerBase
    {
        private readonly IEstudianteService _service;

        public EstudianteController(IEstudianteService service)
        {
            _service = service;
        }
        
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var lista = await _service.GetAll();
            return Ok(lista);
        }


        [HttpPost]
        public async Task<IActionResult> Post([FromBody] EstudianteDTO dto)
        {
            var nuevo = await _service.Create(dto);
            return Ok(nuevo);
        }


        [HttpPut]
        public async Task<IActionResult> Put([FromBody] EstudianteDTO dto)
        {
            var actualizado = await _service.Update(dto);

            if (actualizado == null)
                return NotFound("No se encontró el estudiante o falta Id");

            return Ok(actualizado);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _service.Delete(id);

            if (!eliminado)
                return NotFound("No se encontró el estudiante");

            return Ok("Eliminado correctamente");
        }
    }
}