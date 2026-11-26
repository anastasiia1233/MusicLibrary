using MusicLibrary.Domain.Entities;
using CsvHelper;
using Microsoft.EntityFrameworkCore;
using MusicLibrary.Data.Context;
using System.Globalization;
using MusicLibrary.Data.Import;

namespace MusicLibrary.Data.Import
{
    public class MusicDataImporter
    {
        public List<T> ReadCsv<T>(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            return csv.GetRecords<T>().ToList();
        }

        public void SaveData<T>(AppDbContext context, List<T> records, DbSet<T> dbSet) where T : class
        {
            dbSet.AddRange(records);
            context.SaveChanges();
        }

        public void ImportArtists(AppDbContext context, string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            csv.Context.RegisterClassMap<ArtistMap>();

            var artists = csv.GetRecords<Artist>()
                .GroupBy(a => a.ArtistId)
                .Select(g => g.First())
                .ToList();

            var existingIds = context.Artists
                .Select(a => a.ArtistId)
                .ToHashSet();

            var newArtists = artists
                .Where(a => !existingIds.Contains(a.ArtistId))
                .ToList();

            context.Artists.AddRange(newArtists);
            context.SaveChanges();
        }

        public void ImportAlbums(AppDbContext context, string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            csv.Context.RegisterClassMap<AlbumMap>();

            var albums = csv.GetRecords<Album>()
                .GroupBy(a => a.AlbumId)
                .Select(g => g.First())
                .ToList();

            var existingIds = context.Albums.Select(a => a.AlbumId).ToHashSet();

            var newAlbums = albums
                .Where(a => !existingIds.Contains(a.AlbumId) && (a.ArtistId == null || context.Artists.Any(ar => ar.ArtistId == a.ArtistId)))
                .ToList();

            context.Albums.AddRange(newAlbums);
            context.SaveChanges();
        }

        public void ImportTracks(AppDbContext context, string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            csv.Context.RegisterClassMap<TrackMap>();

            var tracks = csv.GetRecords<Track>()
                .GroupBy(t => t.TrackId)
                .Select(g => g.First())
                .ToList();

            var existingIds = context.Tracks.Select(t => t.TrackId).ToHashSet();

            var newTracks = tracks
                .Where(t => !existingIds.Contains(t.TrackId) && context.Albums.Any(a => a.AlbumId == t.AlbumId))
                .ToList();

            context.Tracks.AddRange(newTracks);
            context.SaveChanges();
        }

        public void ImportTrackArtists(AppDbContext context)
        {
            var tracks = context.Tracks
                .Where(t => t.ArtistsId != null)
                .ToList();

            var artistIds = context.Artists
                .Select(a => a.ArtistId)
                .ToHashSet();

            var existingLinks = context.TrackArtists
                .Select(ta => new { ta.TrackId, ta.ArtistId })
                .ToList();

            var newLinks = new List<TrackArtist>();

            foreach (var track in tracks)
            {
                var ids = track.ArtistsId!
                    .Trim('[', ']')
                    .Replace("'", "")
                    .Replace("\"", "")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries);

                foreach (var id in ids)
                {
                    var artistId = id.Trim();

                    if (artistIds.Contains(artistId) &&
                        !existingLinks.Any(x => x.TrackId == track.TrackId && x.ArtistId == artistId))
                    {
                        newLinks.Add(new TrackArtist
                        {
                            TrackId = track.TrackId,
                            ArtistId = artistId
                        });
                    }
                }
            }

            context.TrackArtists.AddRange(newLinks);
            context.SaveChanges();
        }

        public void ImportAudioFeatures(AppDbContext context, string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            csv.Context.RegisterClassMap<AudioFeaturesMap>();

            csv.Read();
            csv.ReadHeader();

            var trackIds = context.Tracks.Select(t => t.TrackId).ToHashSet();
            var existingIds = context.AudioFeatures.Select(f => f.TrackId).ToHashSet();
            var batch = new List<AudioFeatures>();

            while (csv.Read())
            {
                var feature = csv.GetRecord<AudioFeatures>();

                if (trackIds.Contains(feature.TrackId) && existingIds.Add(feature.TrackId))
                {
                    batch.Add(feature);
                }

                if (batch.Count == 1000)
                {
                    context.AudioFeatures.AddRange(batch);
                    context.SaveChanges();
                    batch.Clear();
                    context.ChangeTracker.Clear();
                }
            }

            if (batch.Count > 0)
            {
                context.AudioFeatures.AddRange(batch);
                context.SaveChanges();
                context.ChangeTracker.Clear();
            }
        }

        public void ImportLyricsFeatures(AppDbContext context, string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            csv.Context.RegisterClassMap<LyricsFeaturesMap>();

            var trackIds = context.Tracks.Select(t => t.TrackId).ToHashSet();
            var existingIds = context.LyricsFeatures.Select(f => f.TrackId).ToHashSet();
            var batch = new List<LyricsFeatures>();

            while (csv.Read())
            {
                var feature = csv.GetRecord<LyricsFeatures>();

                if (trackIds.Contains(feature.TrackId) && existingIds.Add(feature.TrackId))
                {
                    batch.Add(feature);
                }

                if (batch.Count == 1000)
                {
                    context.LyricsFeatures.AddRange(batch);
                    context.SaveChanges();
                    batch.Clear();
                }
            }

            if (batch.Count > 0)
            {
                context.LyricsFeatures.AddRange(batch);
                context.SaveChanges();
            }
        }

    }
}
