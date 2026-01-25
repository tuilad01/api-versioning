using System.Security;
using api_versioning.Dto;
using api_versioning.Models;
using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api_versioning.Controllers
{

    [ApiVersion(1.0)]
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ApiVersioningDbContext _context;

        public RoleController(IMapper mapper, ApiVersioningDbContext context)
        {
            _mapper = mapper;
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Role>>> GetRoles()
        {
            var roles = await _context.Roles.ToListAsync();
            return Ok(roles);
        }

        [HttpGet("{code}")]
        public async Task<ActionResult<RoleDto>> GetRoleByCode(string code)
        {
            var role = await _context.Roles.Include(r => r.RolePermissions)
            .Select(r => new RoleDto
            {
                Id = r.Id,
                Code = r.Code,
                Name = r.Name,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt,
                Permissions = r.RolePermissions.Select(rp => new PermissionDto
                {
                    Id = rp.Permission.Id,
                    Code = rp.Permission.Code
                })
            })
            .FirstOrDefaultAsync(r => r.Code == code);
            if (role == null)
            {
                return NotFound();
            }
            return Ok(role);
        }
    }
}