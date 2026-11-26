namespace MusicLibrary.Domain.Entities
{
    public class TrackArtist
    {
        public string TrackId { get; set; } = string.Empty;
        public string ArtistId { get; set; } = string.Empty;

        public Track Track { get; set; } = null!;
        public Artist Artist { get; set; } = null!;
    }
}
