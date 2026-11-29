using MusicLibrary.Data.Context;
using MusicLibrary.Domain.Entities;
using MusicLibrary.Repositories.Interfaces;

namespace MusicLibrary.Repositories.Implementations
{
    public class ArtistRepository : Repository<Artist>, IArtistRepository
    {
        public ArtistRepository(AppDbContext context) : base(context)
        {
        }

        public Artist? GetById(string artistId)
        {
            return _dbSet.FirstOrDefault(a => a.ArtistId == artistId);
        }

        public List<Artist> SearchByName(string name)
        {
            return _dbSet
                .Where(a => a.Name.Contains(name))
                .ToList();
        }
        public bool HasAlbums(string artistId)
        {
            return _context.Albums.Any(a => a.ArtistId == artistId);
        }

        public bool HasTrackLinks(string artistId)
        {
            return _context.TrackArtists.Any(ta => ta.ArtistId == artistId);
        }
    }
}