using System;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace FileManagementData;
public class UserRepository : IUserRepository
{
    protected readonly DBContext _context;
    public UserRepository(DBContext context)
    {
        _context = context;
    }
    public async Task<User> GetAsync(Expression<Func<User, bool>> condition)
    {
        var data = await _context.Users.Where(condition).FirstOrDefaultAsync();
        return data;
    }
    public async Task<commonUserModel> GetUserDetails(Expression<Func<User, bool>> condition)
    {
        var data = await (from u in _context.Users.Where(condition)
                              //   join ur in _context.UserRoles.Where(x => x.Active == 1) on u.Id equals ur.UserId
                              //   join r in _context.RoleMasters.Where(x => x.Active == 1) on ur.RoleId equals r.Id
                          select new commonUserModel
                          {
                              UserId = u.Id,
                              UserName = u.UserName,
                              Password = u.Password,
                              // Role = r.Description,
                              FirstName = u.FirstName,
                              LastName = u.LastName
                          }).FirstOrDefaultAsync();

        return data;
    }

    public async Task<Response> SaveUser(User entity)
    {
        _context.Users.Add(entity);
        _context.SaveChanges();
        return await Task.FromResult(new Response());
    }

}