
using CsvHelper.Configuration;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Data.Import
{
    public class AlbumMap : ClassMap<Album>
    {
        public AlbumMap()
        {
            Map(x => x.AlbumType).Name("album_type");
            Map(x => x.ArtistId).Name("artist_id");
            Map(x => x.AvailableMarkets).Name("available_markets");
            Map(x => x.ExternalUrls).Name("external_urls");
            Map(x => x.Href).Name("href");
            Map(x => x.AlbumId).Name("id");
            Map(x => x.Images).Name("images");
            Map(x => x.Name).Name("name");
            Map(x => x.ReleaseDate).Name("release_date");
            Map(x => x.ReleaseDatePrecision).Name("release_date_precision");
            Map(x => x.TotalTracks).Name("total_tracks");
            Map(x => x.TrackId).Name("track_id");
            Map(x => x.TrackNamePrev).Name("track_name_prev");
            Map(x => x.Type).Name("type");
        }
    }
}
