using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using App.Data;       // o donde esté tu AppDbContext
using App.Modules.Login.Infraestructure.Web.DTOs;
using BCrypt.Net;
using App.Modules.Login.Domine.Interfaces;


namespace App.Modules.Login.Infraestructure.Web.Services
{
    public class AuthService : IRepositorioUsuario
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> CompararEmail(string Email)
        {
            try
            {
                // Buscar el usuario por email
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == Email);
                // Si no se encuentra el usuario, retornar null o lanzar una excepción
                if (user == null)
                {
                    throw new Exception("No se encontro un usuario con ese email");
                }
                return user.PasswordHash;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al comparar email", ex);
            }
        }

        public bool VerificarContrasenas(string password, string passwordHash)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(password, passwordHash);
            }
            catch (Exception ex)
            {
                throw new Exception("Hubo un error al comparar las contrasenas", ex);
            }
        }
    }
}
