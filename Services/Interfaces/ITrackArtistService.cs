using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Services.Interfaces
{
    public interface ITrackArtistService
    {
        List<TrackArtist> GetAll();
        List<TrackArtist> GetByTrackId(string trackId);
        List<TrackArtist> GetByArtistId(string artistId);
        void Add(TrackArtist trackArtist);
        void Delete(TrackArtist trackArtist);
        void UpdateRelation(string oldTrackId, string oldArtistId, string newTrackId, string newArtistId);
    }
}