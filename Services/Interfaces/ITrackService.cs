using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Services.Interfaces
{
    public interface ITrackService
    {
        List<Track> GetAllTracks();
        Track? GetTrackById(string trackId);
        List<Track> SearchTracks(string name);
        void AddTrack(Track track);
        void UpdateTrack(Track track);
        void DeleteTrack(string trackId);
    }
}