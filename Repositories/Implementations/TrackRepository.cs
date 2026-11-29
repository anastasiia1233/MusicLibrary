using MusicLibrary.Data.Context;
using MusicLibrary.Domain.Entities;
using MusicLibrary.Repositories.Interfaces;

namespace MusicLibrary.Repositories.Implementations
{
    public class TrackRepository : Repository<Track>, ITrackRepository
    {
        public TrackRepository(AppDbContext context) : base(context)
        {
        }

        public Track? GetById(string trackId)
        {
            return _dbSet.FirstOrDefault(t => t.TrackId == trackId);
        }

        public List<Track> SearchByName(string name)
        {
            return _dbSet
                .Where(t => t.Name.Contains(name))
                .ToList();
        }
    }
}