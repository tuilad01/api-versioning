using System.ComponentModel.DataAnnotations.Schema;

namespace api_versioning.Data
{
    public class User
    {
        public Guid Id { get; set; } = Guid.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
}
