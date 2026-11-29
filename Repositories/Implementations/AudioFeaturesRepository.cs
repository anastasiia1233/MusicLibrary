using MusicLibrary.Data.Context;
using MusicLibrary.Domain.Entities;
using MusicLibrary.Repositories.Interfaces;

namespace MusicLibrary.Repositories.Implementations
{
    public class AudioFeaturesRepository : Repository<AudioFeatures>, IAudioFeaturesRepository
    {
        public AudioFeaturesRepository(AppDbContext context) : base(context)
        {
        }

        public AudioFeatures? GetByTrackId(string trackId)
        {
            return _dbSet.FirstOrDefault(a => a.TrackId == trackId);
        }
    }
}