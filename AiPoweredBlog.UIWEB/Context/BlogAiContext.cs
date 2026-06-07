using AiPoweredBlog.UIWEB.Entities;
using Microsoft.EntityFrameworkCore;

namespace AiPoweredBlog.UIWEB.Context
{
    public class BlogAiContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=DbBlogAi;Integrated Security=True;TrustServerCertificate=True;");
        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Article> Articles { get; set; }

        public DbSet<About> Abouts { get; set; }

        public DbSet<Contact> Contacts { get; set; }

        public DbSet<TradingVideo> TradingVideos { get; set; }
    }
}
