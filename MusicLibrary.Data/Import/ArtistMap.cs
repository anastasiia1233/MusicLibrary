
using CsvHelper.Configuration;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Data.Import
{
    public class ArtistMap : ClassMap<Artist>
    {
        public ArtistMap()
        {
            Map(x => x.ArtistId).Name("id");
            Map(x => x.ArtistPopularity).Name("artist_popularity");
            Map(x => x.Followers).Name("followers");
            Map(x => x.Genres).Name("genres");
            Map(x => x.Name).Name("name");
            Map(x => x.TrackId).Name("track_id");
            Map(x => x.TrackNamePrev).Name("track_name_prev");
            Map(x => x.Type).Name("type");
        }
    }
}
