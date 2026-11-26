using CsvHelper.Configuration;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Data.Import
{
    public class LyricsFeaturesMap : ClassMap<LyricsFeatures>
    {
        public LyricsFeaturesMap()
        {
            Map(x => x.TrackId).Name("track_id");
            Map(x => x.MeanSyllablesWord).Name("mean_syllables_word");
            Map(x => x.MeanWordsSentence).Name("mean_words_sentence");
            Map(x => x.NSentences).Name("n_sentences");
            Map(x => x.NWords).Name("n_words");
            Map(x => x.SentenceSimilarity).Name("sentence_similarity");
            Map(x => x.VocabularyWealth).Name("vocabulary_wealth");
            Map(x => x.Track).Ignore();
        }
    }
}