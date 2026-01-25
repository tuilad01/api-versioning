namespace api_versioning.Models
{
    public class RolePermission
    {
        public Guid RoleId { get; set; } = Guid.Empty;
        public Role Role { get; set; } = null!;
        public Guid PermissionId { get; set; } = Guid.Empty;
        public Permission Permission { get; set; } = null!;
    }
}