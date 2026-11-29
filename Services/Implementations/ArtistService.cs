using MusicLibrary.Domain.Entities;
using MusicLibrary.Repositories.Interfaces;
using MusicLibrary.Services.Interfaces;

namespace MusicLibrary.Services.Implementations
{
    public class ArtistService : IArtistService
    {
        private readonly IArtistRepository _artistRepository;

        public ArtistService(IArtistRepository artistRepository)
        {
            _artistRepository = artistRepository;
        }

        public List<Artist> GetAllArtists()
        {
            return _artistRepository.GetAll();
        }

        public Artist? GetArtistById(string artistId)
        {
            return _artistRepository.GetById(artistId);
        }

        public List<Artist> SearchArtists(string name)
        {
            return _artistRepository.SearchByName(name);
        }

        public void AddArtist(Artist artist)
        {
            if (string.IsNullOrWhiteSpace(artist.Name))
                throw new Exception("Ім'я виконавця не може бути порожнім.");

            _artistRepository.Add(artist);
            _artistRepository.SaveChanges();
        }

        public void UpdateArtist(Artist artist)
        {
            if (string.IsNullOrWhiteSpace(artist.Name))
                throw new Exception("Ім'я виконавця не може бути порожнім.");

            _artistRepository.Update(artist);
            _artistRepository.SaveChanges();
        }

        public void DeleteArtist(string artistId)
        {
            var artist = _artistRepository.GetById(artistId);

            if (artist == null)
                throw new Exception("Виконавця не знайдено.");

            if (_artistRepository.HasAlbums(artistId))
                throw new Exception("Не можна видалити виконавця, оскільки він має пов'язані альбоми.");

            if (_artistRepository.HasTrackLinks(artistId))
                throw new Exception("Не можна видалити виконавця, оскільки він пов'язаний із треками.");

            _artistRepository.Delete(artist);
            _artistRepository.SaveChanges();
        }
    }
}