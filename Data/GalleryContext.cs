using Microsoft.EntityFrameworkCore;
using AboriginalArtGalleryAPI.Models;

namespace AboriginalArtGalleryAPI.Data
{
    public class GalleryContext : DbContext
    {
        public GalleryContext(DbContextOptions<GalleryContext> options)
            : base(options)
        {
        }

        public DbSet<Artist> Artists { get; set; }

        public DbSet<Artifact> Artifacts { get; set; }

        public DbSet<Exhibition> Exhibitions { get; set; }

        public DbSet<User> Users { get; set; }
    }
}