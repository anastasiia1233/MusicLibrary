using MusicLibrary.Domain.Entities;
using MusicLibrary.Repositories.Interfaces;
using MusicLibrary.Services.Interfaces;

namespace MusicLibrary.Services.Implementations
{
    public class AudioFeaturesService : IAudioFeaturesService
    {
        private readonly IAudioFeaturesRepository _audioFeaturesRepository;

        public AudioFeaturesService(IAudioFeaturesRepository audioFeaturesRepository)
        {
            _audioFeaturesRepository = audioFeaturesRepository;
        }

        public List<AudioFeatures> GetAll()
        {
            return _audioFeaturesRepository.GetAll();
        }

        public AudioFeatures? GetByTrackId(string trackId)
        {
            return _audioFeaturesRepository.GetByTrackId(trackId);
        }

        public void Add(AudioFeatures audioFeatures)
        {
            _audioFeaturesRepository.Add(audioFeatures);
            _audioFeaturesRepository.SaveChanges();
        }

        public void Update(AudioFeatures audioFeatures)
        {
            _audioFeaturesRepository.Update(audioFeatures);
            _audioFeaturesRepository.SaveChanges();
        }

        public void Delete(string trackId)
        {
            AudioFeatures? audioFeatures = _audioFeaturesRepository.GetByTrackId(trackId);

            if (audioFeatures == null)
                throw new Exception("Аудіохарактеристики не знайдено.");

            _audioFeaturesRepository.Delete(audioFeatures);
            _audioFeaturesRepository.SaveChanges();
        }
    }
}