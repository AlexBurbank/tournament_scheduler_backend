using tournament_scheduler.Models;

namespace tournament_scheduler.Interfaces
{
    public interface IVenueHelperService
    {
        List<(DateTime, DateTime)> get_venue_game_times(Venue_availability venue_availability, int setupTimeBetweenMatches, int matchDurationMinutes = 90);
        //List<int> Get_number_of_games_by_venue(List<int> venueAvailabilities, int setupTimeBetweenMatches, int matchDurationMinutes = 90);
    }
}