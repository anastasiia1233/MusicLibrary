using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Repositories.Interfaces
{
    public interface ITrackRepository : IRepository<Track>
    {
        Track? GetById(string trackId);
        List<Track> SearchByName(string name);
    }
}
