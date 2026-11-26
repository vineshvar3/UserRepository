using Microsoft.EntityFrameworkCore;
using User.Domain.Entities;
using UserEntity = User.Domain.Entities.User;

namespace User.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserEntity> Users { get; set; }
    }
}