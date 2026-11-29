using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Repositories.Interfaces
{
    public interface ITrackArtistRepository : IRepository<TrackArtist>
    {
        List<TrackArtist> GetByTrackId(string trackId);
        List<TrackArtist> GetByArtistId(string artistId);
    }
}