namespace MusicLibrary.Domain.Entities
{
    public class Track
    {
        public string TrackId { get; set; } = string.Empty;
        public double? Acousticness { get; set; }
        public string AlbumId { get; set; } = string.Empty;
        public string? AnalysisUrl { get; set; }
        public string? ArtistsId { get; set; }
        public string? AvailableMarkets { get; set; }
        public string? Country { get; set; }
        public double? Danceability { get; set; }
        public int? DiscNumber { get; set; }
        public int? DurationMs { get; set; }
        public double? Energy { get; set; }
        public string? Href { get; set; }
        public double? Instrumentalness { get; set; }
        public int? Key { get; set; }
        public double? Liveness { get; set; }
        public double? Loudness { get; set; }
        public string? Lyrics { get; set; }
        public int? Mode { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Playlist { get; set; }
        public int? Popularity { get; set; }
        public string? PreviewUrl { get; set; }
        public double? Speechiness { get; set; }
        public double? Tempo { get; set; }
        public int? TimeSignature { get; set; }
        public string? TrackHref { get; set; }
        public string? TrackNamePrev { get; set; }
        public int? TrackNumber { get; set; }
        public string? Uri { get; set; }
        public double? Valence { get; set; }
        public string? Type { get; set; }

        public Album? Album { get; set; }
        public ICollection<TrackArtist> TrackArtists { get; set; } = new List<TrackArtist>();
        public AudioFeatures? AudioFeatures { get; set; }
        public LyricsFeatures? LyricsFeatures { get; set; }
    }
}
