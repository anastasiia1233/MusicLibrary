namespace MusicLibrary.Services.Interfaces
{
    public interface IMusicDataImportService
    {
        void ImportArtists(string filePath);
        void ImportAlbums(string filePath);
        void ImportTracks(string filePath);
        void ImportTrackArtists();
        void ImportAudioFeatures(string filePath);
        void ImportLyricsFeatures(string filePath);
    }
}