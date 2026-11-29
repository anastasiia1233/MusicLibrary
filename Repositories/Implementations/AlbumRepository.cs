using MusicLibrary.Data.Context;
using MusicLibrary.Domain.Entities;
using MusicLibrary.Repositories.Interfaces;

namespace MusicLibrary.Repositories.Implementations
{
    public class AlbumRepository : Repository<Album>, IAlbumRepository
    {
        public AlbumRepository(AppDbContext context) : base(context)
        {
        }

        public Album? GetById(string albumId)
        {
            return _dbSet.FirstOrDefault(a => a.AlbumId == albumId);
        }

        public List<Album> SearchByName(string name)
        {
            return _dbSet
                .Where(a => a.Name.Contains(name))
                .ToList();
        }
        public bool HasTracks(string albumId)
        {
            return _context.Tracks.Any(t => t.AlbumId == albumId);
        }
    }
}