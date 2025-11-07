namespace App.Modules.Login.Domine.Interfaces
{
    public interface IRepositorioUsuario
    {
        Task<string> CompararEmail(string email);
        bool VerificarContrasenas(string password, string passwordHash);
    }
}

