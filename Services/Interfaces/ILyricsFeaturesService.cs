using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Services.Interfaces
{
    public interface ILyricsFeaturesService
    {
        List<LyricsFeatures> GetAll();
        LyricsFeatures? GetByTrackId(string trackId);
        void Add(LyricsFeatures lyricsFeatures);
        void Update(LyricsFeatures lyricsFeatures);
        void Delete(string trackId);
    }
}