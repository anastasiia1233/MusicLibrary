using MusicLibrary.Domain.Entities;
using MusicLibrary.Repositories.Interfaces;
using MusicLibrary.Services.Interfaces;

namespace MusicLibrary.Services.Implementations
{
    public class LyricsFeaturesService : ILyricsFeaturesService
    {
        private readonly ILyricsFeaturesRepository _lyricsFeaturesRepository;

        public LyricsFeaturesService(ILyricsFeaturesRepository lyricsFeaturesRepository)
        {
            _lyricsFeaturesRepository = lyricsFeaturesRepository;
        }

        public List<LyricsFeatures> GetAll()
        {
            return _lyricsFeaturesRepository.GetAll();
        }

        public LyricsFeatures? GetByTrackId(string trackId)
        {
            return _lyricsFeaturesRepository.GetByTrackId(trackId);
        }

        public void Add(LyricsFeatures lyricsFeatures)
        {
            _lyricsFeaturesRepository.Add(lyricsFeatures);
            _lyricsFeaturesRepository.SaveChanges();
        }

        public void Update(LyricsFeatures lyricsFeatures)
        {
            _lyricsFeaturesRepository.Update(lyricsFeatures);
            _lyricsFeaturesRepository.SaveChanges();
        }

        public void Delete(string trackId)
        {
            LyricsFeatures? lyricsFeatures = _lyricsFeaturesRepository.GetByTrackId(trackId);

            if (lyricsFeatures == null)
                throw new Exception("Текстові характеристики не знайдено.");

            _lyricsFeaturesRepository.Delete(lyricsFeatures);
            _lyricsFeaturesRepository.SaveChanges();
        }
    }
}