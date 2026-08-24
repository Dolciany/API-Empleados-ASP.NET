using Microsoft.AspNetCore.Mvc;
using Parcial1.Models;

namespace Parcial1.Controllers
{
    [ApiController]
    [Route("api/empleados")]
    public class EmpleadosController : ControllerBase
    {
        [HttpPost("registrarEmpleado")]
        public IActionResult RegistrarEmpleado([FromBody] Empleado empleado)
        {
            return Ok(new
            {
                mensaje = "Empleado recibido correctamente",
                empleado = empleado
            });
        }
    }
}