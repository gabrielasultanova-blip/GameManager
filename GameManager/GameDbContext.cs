using GameManager.Configurations;
using GameManager.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace GameManager
{
    public class GameDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public GameDbContext(DbContextOptions<GameDbContext> options)
            : base(options)
        {
        }

        public DbSet<Game> Games { get; set; }
        public DbSet<Character> Characters { get; set; }
        public DbSet<Weapon> Weapons { get; set; }
        public DbSet<CharacterWeapon> CharacterWeapons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new CharacterConfiguration());
            modelBuilder.ApplyConfiguration(new GameConfiguration());
            modelBuilder.ApplyConfiguration(new WeaponConfiguration());
            modelBuilder.ApplyConfiguration(new CharacterWeaponConfiguration());

            modelBuilder.ApplyConfiguration(new UserConfiguration());
        }
    }
}
