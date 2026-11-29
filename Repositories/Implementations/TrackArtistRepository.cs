using MusicLibrary.Data.Context;
using MusicLibrary.Domain.Entities;
using MusicLibrary.Repositories.Interfaces;

namespace MusicLibrary.Repositories.Implementations
{
    public class TrackArtistRepository : Repository<TrackArtist>, ITrackArtistRepository
    {
        public TrackArtistRepository(AppDbContext context) : base(context)
        {
        }

        public List<TrackArtist> GetByTrackId(string trackId)
        {
            return _dbSet
                .Where(ta => ta.TrackId == trackId)
                .ToList();
        }

        public List<TrackArtist> GetByArtistId(string artistId)
        {
            return _dbSet
                .Where(ta => ta.ArtistId == artistId)
                .ToList();
        }
    }
}