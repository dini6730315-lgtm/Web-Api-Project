namespace Entities
{
    public class Login
    {
        public string Email { get; set; }
        //In C#, properties are written in PascalCase: Password. The data file stores the current names: if you rename them, set PropertyNameCaseInsensitive = true in the JsonSerializerOptions, so the existing file still loads
        public string password { get; set; }
    }
}
