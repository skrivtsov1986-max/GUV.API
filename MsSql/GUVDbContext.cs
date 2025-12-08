using Microsoft.EntityFrameworkCore;

namespace WebApi.MsSql
{
    public class GUVDbContext : DbContext
    {
        public GUVDbContext() : base()
        {
        }
        public GUVDbContext(DbContextOptions<GUVDbContext> options) : base(options)
        {
        }

        
    }
}
