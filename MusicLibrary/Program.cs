using System;
using MusicLibrary.Data.Context;
using MusicLibrary.Repositories.Implementations;
using MusicLibrary.Services.Implementations;

namespace MusicLibrary
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var trackRepository = new TrackRepository(context);
            var albumRepository = new AlbumRepository(context);
            var artistRepository = new ArtistRepository(context);
            var trackArtistRepository = new TrackArtistRepository(context);
            var audioFeaturesRepository = new AudioFeaturesRepository(context);
            var lyricsFeaturesRepository = new LyricsFeaturesRepository(context);

            var trackService = new TrackService(trackRepository);
            var albumService = new AlbumService(albumRepository);
            var artistService = new ArtistService(artistRepository);
            var trackArtistService = new TrackArtistService(trackArtistRepository);
            var audioFeaturesService = new AudioFeaturesService(audioFeaturesRepository);
            var lyricsFeaturesService = new LyricsFeaturesService(lyricsFeaturesRepository);
            var musicDataImportService = new MusicDataImportService();

            Application.Run(new Form1(
                trackService,
                albumService,
                artistService,
                trackArtistService,
                audioFeaturesService,
                lyricsFeaturesService,
                musicDataImportService));
        }
    }
}