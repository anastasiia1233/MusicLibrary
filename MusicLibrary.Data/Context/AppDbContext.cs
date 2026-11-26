
using Microsoft.EntityFrameworkCore;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Track> Tracks { get; set; }
        public DbSet<Album> Albums { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<TrackArtist> TrackArtists { get; set; }
        public DbSet<AudioFeatures> AudioFeatures { get; set; }
        public DbSet<LyricsFeatures> LyricsFeatures { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Track>(entity =>
            {
                entity.HasKey(t => t.TrackId);
                entity.Property(t => t.TrackId).HasMaxLength(100);
                entity.Property(t => t.Name).IsRequired();
                entity.Property(t => t.AlbumId).HasMaxLength(100);

                entity.HasOne(t => t.Album)
                    .WithMany(a => a.Tracks)
                    .HasForeignKey(t => t.AlbumId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Album>(entity =>
            {
                entity.HasKey(a => a.AlbumId);
                entity.Property(a => a.AlbumId).HasMaxLength(100);
                entity.Property(a => a.Name).IsRequired();
                entity.Property(a => a.ArtistId).HasMaxLength(100);

                entity.HasOne(a => a.Artist)
                    .WithMany(ar => ar.Albums)
                    .HasForeignKey(a => a.ArtistId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Artist>(entity =>
            {
                entity.HasKey(a => a.ArtistId);
                entity.Property(a => a.ArtistId).HasMaxLength(100);
            });

            modelBuilder.Entity<TrackArtist>(entity =>
            {
                entity.HasKey(ta => new { ta.TrackId, ta.ArtistId });

                entity.Property(ta => ta.TrackId).HasMaxLength(100);
                entity.Property(ta => ta.ArtistId).HasMaxLength(100);

                entity.HasOne(ta => ta.Track)
                    .WithMany(t => t.TrackArtists)
                    .HasForeignKey(ta => ta.TrackId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ta => ta.Artist)
                    .WithMany(a => a.TrackArtists)
                    .HasForeignKey(ta => ta.ArtistId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<AudioFeatures>(entity =>
            {
                entity.HasKey(a => a.TrackId);
                entity.Property(a => a.TrackId).HasMaxLength(100);

                entity.HasOne(a => a.Track)
                    .WithOne(t => t.AudioFeatures)
                    .HasForeignKey<AudioFeatures>(a => a.TrackId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<LyricsFeatures>(entity =>
            {
                entity.HasKey(l => l.TrackId);
                entity.Property(l => l.TrackId).HasMaxLength(100);

                entity.HasOne(l => l.Track)
                    .WithOne(t => t.LyricsFeatures)
                    .HasForeignKey<LyricsFeatures>(l => l.TrackId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
