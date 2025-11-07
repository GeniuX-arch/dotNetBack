using Microsoft.AspNetCore.Mvc;

using App.Modules.Login.Application;
using App.Modules.Login.Infraestructure.Web.DTOs;

namespace App.Modules.Login.Infraestructure.Web.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly LoginUsuario _loginUsuario;
        // private readonly RegistrarUsuario _registrarUsuario;

        public AuthController(LoginUsuario loginUsuario
        // RegistrarUsuario registrarUsuario
        )
        {
            _loginUsuario = loginUsuario;
            // _registrarUsuario = registrarUsuario;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            try
            {
                // var token = await _loginUsuario.Ejecutar(loginDto);
                // return Ok(new { token });
                return Ok("Login successful, token would be returned here if implemented.");
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized("Correo o contraseña incorrectos");
            }
        }

        // [HttpPost("register")]
        // public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        // {
        //     try
        //     {
        //         var usuario = await _registrarUsuario.Ejecutar(registerDto);
        //         return Ok(new { message = "Usuario creado", usuario });
        //     }
        //     catch (UnauthorizedAccessException)
        //     {
        //         return Unauthorized("No se puede crear el usuario");
        //     }
        // }
    }
}
