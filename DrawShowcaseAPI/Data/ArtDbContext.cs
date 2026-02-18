using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Models.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace DrawShowcaseAPI.Data {
    public class ArtDbContext : IdentityDbContext<Account> {

        public ArtDbContext (DbContextOptions options) : base(options) {

        }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Art> Arts { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<CategoriesArt> CategoryArt { get; set; } 
        public DbSet<CategoriesArtist> CategoriesArtists { get; set; } 

        protected override void OnModelCreating(ModelBuilder builder) {
            base.OnModelCreating(builder);
            List<IdentityRole> roles = new List<IdentityRole> { 
                new IdentityRole {
                    Id = "1",
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole {
                    Id = "2",
                    Name = "User",
                    NormalizedName = "USER"
                }
            

            };
            builder.Entity<IdentityRole>().HasData(roles);

            builder.Entity<CategoriesArt>()
                .HasKey(ca => new { ca.artId, ca.categoryId });

            builder.Entity<CategoriesArt>()
                .HasOne(ca => ca.Art)
                .WithMany(a => a.categories) 
                .HasForeignKey(ca => ca.artId);

            builder.Entity<CategoriesArt>()
                .HasOne(ca => ca.Categories)
                .WithMany(c => c.Arts)
                .HasForeignKey(ca => ca.categoryId);

            builder.Entity<CategoriesArtist>()
                .HasKey(ca => new { ca.artistId, ca.categoryId });

            builder.Entity<CategoriesArtist>()
                .HasOne(ca => ca.Artist)
                .WithMany(a => a.CategoriesArtist)
                .HasForeignKey(ca => ca.artistId);

            builder.Entity<CategoriesArtist>()
                .HasOne(ca => ca.Categories)
                .WithMany(c => c.Artists)
                .HasForeignKey(ca => ca.categoryId);

        }

    }
}
