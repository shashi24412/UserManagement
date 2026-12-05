using System;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace FileManagementData;
public interface IUserRepository
{
    Task<Response> SaveUser(User entity);
    Task<commonUserModel> GetUserDetails(Expression<Func<User, bool>> condition);
    Task<User> GetAsync(Expression<Func<User, bool>> condition);
}