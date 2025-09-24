using Microsoft.EntityFrameworkCore;
using TSVNET.Models;

namespace TSVNET.Configs
{
    public class TsvDbContext: DbContext
    {
        public TsvDbContext(DbContextOptions<TsvDbContext> options) : base(options) { }
        public virtual DbSet<User> Users { get; set; }
    }
}
