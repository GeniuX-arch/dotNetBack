namespace App.Modules.Login.Domine.Entities;
public class User
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }

    private User()
    {
        Email = string.Empty;
        PasswordHash = string.Empty;
        Name = string.Empty;
    }

    public User(string email, string passwordHash, string name)
    {
        Email = email;
        PasswordHash = passwordHash;
        Name = name;
    }

    public void ChangePassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
    }
}
