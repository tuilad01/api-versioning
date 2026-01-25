using api_versioning.Models;
using Microsoft.EntityFrameworkCore;

namespace api_versioning.Services
{
    public class UserService : IUserService
    {
        private readonly ApiVersioningDbContext _context;

        public UserService(ApiVersioningDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<User>> GetAll()
        {
            return await _context.Users.AsNoTracking().ToListAsync();
        }
    }
}
