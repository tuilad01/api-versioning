using api_versioning.Data;

namespace api_versioning.Services
{
    public interface IUserService
    {
        Task<IReadOnlyList<User>> GetAll();

    }
}
