
using BlogV1.Models;
using BlogV1.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BlogV1.Context

{
    public class BlogDbContext : DbContext
    {
        internal object Contacts;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-DEG1LQD\\SQLEXPRESS01; database=BlogV1; Integrated Security= True; TrustServerCertificate= True");
        }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Contact> contacts { get; set; }
    }
}
