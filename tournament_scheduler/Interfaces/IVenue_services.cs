using tournament_scheduler.Models;

namespace tournament_scheduler.Interfaces
{
    public interface IVenue_services
    {
        List<Game> lay_games_out_into_venues(List<Tournament_venue> venues, List<(int, int)> matchups, int setupTimeBetweenMatches, int matchDurationMinutes = 90);
    }
}