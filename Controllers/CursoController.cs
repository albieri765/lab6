using Lab06_Avilcape.DTOs.Curso;
using Lab06_Avilcape.Services;
using LAB5_Albieri.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace LAB5_Albieri.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CursoController : ControllerBase
    {
        private readonly ICursoService _service;

        public CursoController(ICursoService service)
        {
            _service = service;
        }

        // ✅ GET
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var lista = await _service.Get();
            return Ok(lista);
        }

        // ✅ POST
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CursoCreateDTO dto)
        {
            var nuevo = await _service.Create(dto);
            return Ok(nuevo);
        }

        // ✅ PUT
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] CursoUpdateDTO dto)
        {
            var actualizado = await _service.Update(dto);

            if (actualizado == null)
                return NotFound("No se encontró el curso");

            return Ok(actualizado);
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _service.Delete(id);

            if (!eliminado)
                return NotFound("No se encontró el curso");

            return Ok("Eliminado correctamente");
        }
    }
}