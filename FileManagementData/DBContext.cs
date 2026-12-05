
using System;
using Microsoft.EntityFrameworkCore;
namespace FileManagementData;
public class DBContext : DbContext
{
    public DBContext(DbContextOptions<DBContext> options) : base(options)
    {

    }
    public DbSet<User> Users { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<RoleMaster> RoleMasters { get; set; }
}