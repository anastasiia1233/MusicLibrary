
using CsvHelper.Configuration;
using MusicLibrary.Domain.Entities;
using System.Globalization;

namespace MusicLibrary.Data.Import
{
    public class TrackMap : ClassMap<Track>
    {
        public TrackMap()
        {
            Map(x => x.TrackId).Name("id");
            Map(x => x.Acousticness).Name("acousticness");
            Map(x => x.AlbumId).Name("album_id");
            Map(x => x.AnalysisUrl).Name("analysis_url");
            Map(x => x.ArtistsId).Name("artists_id");
            Map(x => x.AvailableMarkets).Name("available_markets");
            Map(x => x.Country).Name("country");
            Map(x => x.Danceability).Name("danceability");
            Map(x => x.DiscNumber).Convert(args => string.IsNullOrWhiteSpace(args.Row.GetField("disc_number")) ? null : (int?)double.Parse(args.Row.GetField("disc_number")!, CultureInfo.InvariantCulture));
            Map(x => x.DurationMs).Convert(args => string.IsNullOrWhiteSpace(args.Row.GetField("duration_ms")) ? null : (int?)double.Parse(args.Row.GetField("duration_ms")!, CultureInfo.InvariantCulture));
            Map(x => x.Energy).Name("energy");
            Map(x => x.Href).Name("href");
            Map(x => x.Instrumentalness).Name("instrumentalness");
            Map(x => x.Key).Convert(args => string.IsNullOrWhiteSpace(args.Row.GetField("key")) ? null : (int?)double.Parse(args.Row.GetField("key")!, CultureInfo.InvariantCulture));
            Map(x => x.Liveness).Name("liveness");
            Map(x => x.Loudness).Name("loudness");
            Map(x => x.Lyrics).Name("lyrics");
            Map(x => x.Mode).Convert(args => string.IsNullOrWhiteSpace(args.Row.GetField("mode")) ? null : (int?)double.Parse(args.Row.GetField("mode")!, CultureInfo.InvariantCulture));
            Map(x => x.Name).Name("name");
            Map(x => x.Playlist).Name("playlist");
            Map(x => x.Popularity).Convert(args => string.IsNullOrWhiteSpace(args.Row.GetField("popularity")) ? null : (int?)double.Parse(args.Row.GetField("popularity")!, CultureInfo.InvariantCulture));
            Map(x => x.PreviewUrl).Name("preview_url");
            Map(x => x.Speechiness).Name("speechiness");
            Map(x => x.Tempo).Name("tempo");
            Map(x => x.TimeSignature).Convert(args => string.IsNullOrWhiteSpace(args.Row.GetField("time_signature")) ? null : (int?)double.Parse(args.Row.GetField("time_signature")!, CultureInfo.InvariantCulture));
            Map(x => x.TrackHref).Name("track_href");
            Map(x => x.TrackNamePrev).Name("track_name_prev");
            Map(x => x.TrackNumber).Convert(args => string.IsNullOrWhiteSpace(args.Row.GetField("track_number")) ? null : (int?)double.Parse(args.Row.GetField("track_number")!, CultureInfo.InvariantCulture));
            Map(x => x.Uri).Name("uri");
            Map(x => x.Valence).Name("valence");
            Map(x => x.Type).Name("type");
        }
    }
}
