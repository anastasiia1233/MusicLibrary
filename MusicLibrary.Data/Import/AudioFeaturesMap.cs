using CsvHelper.Configuration;
using MusicLibrary.Domain.Entities;
using System.Globalization;

namespace MusicLibrary.Data.Import
{
    public class AudioFeaturesMap : ClassMap<AudioFeatures>
    {
        public AudioFeaturesMap()
        {
            Map(x => x.TrackId).Name("track_id");

            foreach (var property in typeof(AudioFeatures).GetProperties())
            {
                if (property.Name == nameof(AudioFeatures.TrackId) ||
                    property.Name == nameof(AudioFeatures.Track))
                    continue;

                Map(typeof(AudioFeatures), property)
                    .Name(property.Name)
                    .TypeConverterOption.CultureInfo(CultureInfo.InvariantCulture);
            }
        }
    }
}