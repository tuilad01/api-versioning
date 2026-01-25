namespace api_versioning.Models
{
    public class UserRole
    {
        public Guid UserId { get; set; } = Guid.Empty;
        public User User { get; set; } = null!;
        public Guid RoleId { get; set; } = Guid.Empty;
        public Role Role { get; set; } = null!;
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    }
}