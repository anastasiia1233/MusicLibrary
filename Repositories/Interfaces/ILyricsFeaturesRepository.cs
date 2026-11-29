using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Repositories.Interfaces
{
    public interface ILyricsFeaturesRepository : IRepository<LyricsFeatures>
    {
        LyricsFeatures? GetByTrackId(string trackId);
    }
}