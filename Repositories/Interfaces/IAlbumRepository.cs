using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Repositories.Interfaces
{
    public interface IAlbumRepository : IRepository<Album>
    {
        Album? GetById(string albumId);
        List<Album> SearchByName(string name);
        bool HasTracks(string albumId);
    }
}