namespace MusicLibrary.Domain.Entities
{
    public class Artist
    {
        public string ArtistId { get; set; } = string.Empty;
        public int? ArtistPopularity { get; set; }
        public long? Followers { get; set; }
        public string? Genres { get; set; }
        public string? Name { get; set; }
        public string? TrackId { get; set; }
        public string? TrackNamePrev { get; set; }
        public string? Type { get; set; }

        public ICollection<TrackArtist> TrackArtists { get; set; } = new List<TrackArtist>();
        public ICollection<Album> Albums { get; set; } = new List<Album>();
    }
}
