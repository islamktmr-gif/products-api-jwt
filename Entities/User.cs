namespace Entities
{
    public class User:BaseEntity<int>
    {
       
        public string Username { get; set; }=default!;
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string PasswordSalt { get; set; } = default!;

        public List<Role> Roles { get; set; }
    }
}
