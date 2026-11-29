using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Services.Interfaces
{
    public interface IAudioFeaturesService
    {
        List<AudioFeatures> GetAll();
        AudioFeatures? GetByTrackId(string trackId);
        void Add(AudioFeatures audioFeatures);
        void Update(AudioFeatures audioFeatures);
        void Delete(string trackId);
    }
}