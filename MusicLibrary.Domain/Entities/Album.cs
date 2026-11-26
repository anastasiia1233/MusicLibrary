namespace MusicLibrary.Domain.Entities
{
    public class Album
    {
        public string AlbumId { get; set; } = string.Empty;
        public string? AlbumType { get; set; }
        public string? ArtistId { get; set; }
        public string? AvailableMarkets { get; set; }
        public string? ExternalUrls { get; set; }
        public string? Href { get; set; }
        public string? Images { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ReleaseDate { get; set; }
        public string? ReleaseDatePrecision { get; set; }
        public int? TotalTracks { get; set; }
        public string? TrackId { get; set; }
        public string? TrackNamePrev { get; set; }
        public string? Type { get; set; }

        public Artist? Artist { get; set; }
        public ICollection<Track> Tracks { get; set; } = new List<Track>();
    }
}
