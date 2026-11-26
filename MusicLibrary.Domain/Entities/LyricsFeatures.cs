namespace MusicLibrary.Domain.Entities
{
    public class LyricsFeatures
    {
        public string TrackId { get; set; } = string.Empty;
        public double? MeanSyllablesWord { get; set; }
        public double? MeanWordsSentence { get; set; }
        public int? NSentences { get; set; }
        public int? NWords { get; set; }
        public double? SentenceSimilarity { get; set; }
        public double? VocabularyWealth { get; set; }

        public Track Track { get; set; } = null!;
    }
}
