using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TuonelaWiki.Entities;

namespace TuonelaWiki.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Item> Items { get; set; }
        public DbSet<Blueprint> Blueprints { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Npc> Npcs { get; set; }
    }
}