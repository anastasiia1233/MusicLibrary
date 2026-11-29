using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Services.Interfaces
{
    public interface IAlbumService
    {
        List<Album> GetAllAlbums();
        Album? GetAlbumById(string albumId);
        List<Album> SearchAlbums(string name);
        void AddAlbum(Album album);
        void UpdateAlbum(Album album);
        void DeleteAlbum(string albumId);
    }
}