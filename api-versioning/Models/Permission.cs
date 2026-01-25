using System.ComponentModel.DataAnnotations;

namespace api_versioning.Models
{
    public class Permission
    {
        [Key]
        public Guid Id { get; set; } = Guid.Empty;
        
        public string Code { get; set; } = string.Empty;

        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}