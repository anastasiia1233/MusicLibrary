using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Services.Interfaces
{
    public interface IArtistService
    {
        List<Artist> GetAllArtists();
        Artist? GetArtistById(string artistId);
        List<Artist> SearchArtists(string name);
        void AddArtist(Artist artist);
        void UpdateArtist(Artist artist);
        void DeleteArtist(string artistId);
    }
}