using ApiPractice.Models;
using ApiPractice.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiPractice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadosController : ControllerBase
    {
        private readonly IEmpleadosServices _service;

        public EmpleadosController(IEmpleadosServices service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("Listar")]
        public async Task<IActionResult> ListarUsuarios()
        {
            var resultado = await _service.AllUsers();
            return Ok(resultado);
        }

        [HttpPost]
        [Route("Agregar")]
        public async Task<IActionResult> AgregarUsuario([FromBody] Empleado modelo)
        {
            var resultado = await _service.AddUser(modelo);
            // Asumiendo que modelo.Id se llena tras saveChanges en el servicio
            return Ok(resultado);
        }

        [HttpPut]
        [Route("Actualizar")]
        public async Task<IActionResult> ActualizarUsuario([FromBody] Empleado modelo)
        {
            var resultado = await _service.UpdateUser(modelo);
            return Ok(resultado);
        }

        [HttpDelete]
        [Route("Eliminar/{id}")]
        public async Task<IActionResult> EliminarUsuario(int id)
        {
            var resultado = await _service.DeleteUser(id);
            if (resultado == 0)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
