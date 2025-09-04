using HPCAA.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HPCAA.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Existing UserProfiles DbSet
        public DbSet<UserProfile> UserProfiles { get; set; }

        // Add DbSet properties for new models
        public DbSet<Event> Events { get; set; }
        public DbSet<GalleryPhoto> GalleryPhotos { get; set; }
        public DbSet<Notice> Notices { get; set; }
        public DbSet<SliderImage> SliderImages { get; set; }
        public DbSet<FAQ> FAQs { get; set; }

       






        // Optionally override OnModelCreating if you want to configure relationships
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Optional: configure one-to-one or one-to-many relationships explicitly here
            // Example: one-to-one between AppUser and UserProfile
            // builder.Entity<UserProfile>()
            //     .HasOne(up => up.User)
            //     .WithOne()
            //     .HasForeignKey<UserProfile>(up => up.UserId);
        }
    }
}
