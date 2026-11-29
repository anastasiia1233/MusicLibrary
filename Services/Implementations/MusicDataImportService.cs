using MusicLibrary.Data.Context;
using MusicLibrary.Data.Import;
using MusicLibrary.Services.Interfaces;

namespace MusicLibrary.Services.Implementations
{
    public class MusicDataImportService : IMusicDataImportService
    {
        public void ImportArtists(string filePath)
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var importer = new MusicDataImporter();
            importer.ImportArtists(context, filePath);
        }

        public void ImportAlbums(string filePath)
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var importer = new MusicDataImporter();
            importer.ImportAlbums(context, filePath);
        }

        public void ImportTracks(string filePath)
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var importer = new MusicDataImporter();
            importer.ImportTracks(context, filePath);
        }

        public void ImportTrackArtists()
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var importer = new MusicDataImporter();
            importer.ImportTrackArtists(context);
        }

        public void ImportAudioFeatures(string filePath)
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var importer = new MusicDataImporter();
            importer.ImportAudioFeatures(context, filePath);
        }

        public void ImportLyricsFeatures(string filePath)
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var importer = new MusicDataImporter();
            importer.ImportLyricsFeatures(context, filePath);
        }
    }
}