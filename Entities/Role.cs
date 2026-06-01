namespace Entities
{
    public class Role:BaseEntity<int>
    {
        
        public string Name { get; set; } = default!;
        public List<User> Users { get; set; }
    }
}
