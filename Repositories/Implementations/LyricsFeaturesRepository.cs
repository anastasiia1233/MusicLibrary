using MusicLibrary.Data.Context;
using MusicLibrary.Domain.Entities;
using MusicLibrary.Repositories.Interfaces;

namespace MusicLibrary.Repositories.Implementations
{
    public class LyricsFeaturesRepository : Repository<LyricsFeatures>, ILyricsFeaturesRepository
    {
        public LyricsFeaturesRepository(AppDbContext context) : base(context)
        {
        }

        public LyricsFeatures? GetByTrackId(string trackId)
        {
            return _dbSet.FirstOrDefault(l => l.TrackId == trackId);
        }
    }
}