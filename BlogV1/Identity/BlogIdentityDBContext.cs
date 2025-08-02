using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlogV1.Identity
{
    public class BlogIdentityDBContext : IdentityDbContext<BlogIdentityUser, BlogIdentityRole, string>
    {
        public BlogIdentityDBContext(DbContextOptions<BlogIdentityDBContext>options) : base(options)
        {

        }
    }
}
