using MusicLibrary.Domain.Entities;
using MusicLibrary.Repositories.Interfaces;
using MusicLibrary.Services.Interfaces;

namespace MusicLibrary.Services.Implementations
{
    public class TrackService : ITrackService
    {
        private readonly ITrackRepository _trackRepository;

        public TrackService(ITrackRepository trackRepository)
        {
            _trackRepository = trackRepository;
        }

        public List<Track> GetAllTracks()
        {
            return _trackRepository.GetAll();
        }

        public Track? GetTrackById(string trackId)
        {
            return _trackRepository.GetById(trackId);
        }

        public List<Track> SearchTracks(string name)
        {
            return _trackRepository.SearchByName(name);
        }

        public void AddTrack(Track track)
        {
            if (string.IsNullOrWhiteSpace(track.Name))
                throw new Exception("Назва треку не може бути порожньою.");

            _trackRepository.Add(track);
            _trackRepository.SaveChanges();
        }

        public void UpdateTrack(Track track)
        {
            if (string.IsNullOrWhiteSpace(track.Name))
                throw new Exception("Назва треку не може бути порожньою.");

            _trackRepository.Update(track);
            _trackRepository.SaveChanges();
        }

        public void DeleteTrack(string trackId)
        {
            Track? track = _trackRepository.GetById(trackId);

            if (track == null)
                throw new Exception("Трек не знайдено.");

            _trackRepository.Delete(track);
            _trackRepository.SaveChanges();
        }
    }
}