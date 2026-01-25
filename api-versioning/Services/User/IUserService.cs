using api_versioning.Models;

namespace api_versioning.Services
{
    public interface IUserService
    {
        Task<IReadOnlyList<User>> GetAll();

    }
}
