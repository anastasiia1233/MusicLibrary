using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Repositories.Interfaces
{
    public interface IAudioFeaturesRepository : IRepository<AudioFeatures>
    {
        AudioFeatures? GetByTrackId(string trackId);
    }
}