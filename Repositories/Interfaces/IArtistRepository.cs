using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Repositories.Interfaces
{
    public interface IArtistRepository : IRepository<Artist>
    {
        Artist? GetById(string artistId);
        List<Artist> SearchByName(string name);
        bool HasAlbums(string artistId);
        bool HasTrackLinks(string artistId);
    }
}