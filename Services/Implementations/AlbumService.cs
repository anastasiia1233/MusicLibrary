using MusicLibrary.Domain.Entities;
using MusicLibrary.Repositories.Implementations;
using MusicLibrary.Repositories.Interfaces;
using MusicLibrary.Services.Interfaces;

namespace MusicLibrary.Services.Implementations
{
    public class AlbumService : IAlbumService
    {
        private readonly IAlbumRepository _albumRepository;

        public AlbumService(IAlbumRepository albumRepository)
        {
            _albumRepository = albumRepository;
        }

        public List<Album> GetAllAlbums()
        {
            return _albumRepository.GetAll();
        }

        public Album? GetAlbumById(string albumId)
        {
            return _albumRepository.GetById(albumId);
        }

        public List<Album> SearchAlbums(string name)
        {
            return _albumRepository.SearchByName(name);
        }

        public void AddAlbum(Album album)
        {
            if (string.IsNullOrWhiteSpace(album.Name))
                throw new Exception("Назва альбому не може бути порожньою.");

            _albumRepository.Add(album);
            _albumRepository.SaveChanges();
        }

        public void UpdateAlbum(Album album)
        {
            if (string.IsNullOrWhiteSpace(album.Name))
                throw new Exception("Назва альбому не може бути порожньою.");

            _albumRepository.Update(album);
            _albumRepository.SaveChanges();
        }

        public void DeleteAlbum(string albumId)
        {
            var album = _albumRepository.GetById(albumId);

            if (album == null)
                throw new Exception("Альбом не знайдено.");

            if (_albumRepository.HasTracks(albumId))
                throw new Exception("Не можна видалити альбом, оскільки до нього прив'язані треки.");

            _albumRepository.Delete(album);
            _albumRepository.SaveChanges();
        }
    }
}