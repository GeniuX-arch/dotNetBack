namespace App.Configuration
{
    public class DbSettings
    {
        public string Host { get; set; }  = string.Empty;
        public string Port { get; set; } = "3306"; // Default MySQL port
        public string Name { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

    }
}
