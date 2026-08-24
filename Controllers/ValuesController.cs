using Microsoft.AspNetCore.Mvc;
using Parcial1.Models;

namespace Parcial1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        [HttpPost]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request.Usuario == "admin" && request.Password == "1234")
            {
                return Ok(new
                {
                    mensaje = "Inicio de sesión correcto"
                });
            }

            return Unauthorized(new
            {
                mensaje = "Usuario o contraseña incorrectos"
            });
        }
    }
}