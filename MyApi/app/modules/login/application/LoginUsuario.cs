using App.Modules.Login.Infraestructure.Web.DTOs;
using App.Modules.Login.Infraestructure.Web.Services;

namespace App.Modules.Login.Application
{
    public class LoginUsuario
    {
        private readonly AuthService _service;

        public LoginUsuario(AuthService service)
        {
            _service = service;
        }

        public async Task<string> Ejecutar(LoginDto loginDto)
        {
            var password = await _service.CompararEmail(loginDto.Email);

            if (password == null || !_service.VerificarContrasenas(loginDto.Password, password))
                throw new UnauthorizedAccessException("Credenciales inválidas");

            // Generar JWT u otro token aquí
            var token = "Aquí generas el JWT";

            return token;
        }
    }
}
