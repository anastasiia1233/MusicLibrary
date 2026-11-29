using MusicLibrary.Domain.Entities;
using MusicLibrary.Repositories.Interfaces;
using MusicLibrary.Services.Interfaces;

namespace MusicLibrary.Services.Implementations
{
    public class TrackArtistService : ITrackArtistService
    {
        private readonly ITrackArtistRepository _trackArtistRepository;

        public TrackArtistService(ITrackArtistRepository trackArtistRepository)
        {
            _trackArtistRepository = trackArtistRepository;
        }

        public List<TrackArtist> GetAll()
        {
            return _trackArtistRepository.GetAll();
        }

        public List<TrackArtist> GetByTrackId(string trackId)
        {
            return _trackArtistRepository.GetByTrackId(trackId);
        }

        public List<TrackArtist> GetByArtistId(string artistId)
        {
            return _trackArtistRepository.GetByArtistId(artistId);
        }

        public void Add(TrackArtist trackArtist)
        {
            _trackArtistRepository.Add(trackArtist);
            _trackArtistRepository.SaveChanges();
        }

        public void Delete(TrackArtist trackArtist)
        {
            _trackArtistRepository.Delete(trackArtist);
            _trackArtistRepository.SaveChanges();
        }
        public void UpdateRelation(string oldTrackId, string oldArtistId, string newTrackId, string newArtistId)
        {
            var oldRelation = _trackArtistRepository.GetAll()
                .FirstOrDefault(ta => ta.TrackId == oldTrackId && ta.ArtistId == oldArtistId);

            if (oldRelation == null)
                throw new Exception("Зв'язок не знайдено.");

            bool alreadyExists = _trackArtistRepository.GetAll()
                .Any(ta => ta.TrackId == newTrackId && ta.ArtistId == newArtistId);

            if (alreadyExists && (oldTrackId != newTrackId || oldArtistId != newArtistId))
                throw new Exception("Такий зв'язок між треком і виконавцем уже існує.");

            _trackArtistRepository.Delete(oldRelation);

            _trackArtistRepository.Add(new TrackArtist
            {
                TrackId = newTrackId,
                ArtistId = newArtistId
            });

            _trackArtistRepository.SaveChanges();
        }
    }
}