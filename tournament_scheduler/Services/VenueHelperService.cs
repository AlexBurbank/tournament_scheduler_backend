using tournament_scheduler.Interfaces;
using tournament_scheduler.Models;

namespace tournament_scheduler.Services
{
    public class VenueHelperService : IVenueHelperService
    {
        public List<(DateTime, DateTime)> get_venue_game_times(Venue_availability venue_availability, int setupTimeBetweenMatches, int matchDurationMinutes = 90)
        {
            var game_times = new List<(DateTime, DateTime)>();
            DateTime time = venue_availability.available_from.AddMinutes(setupTimeBetweenMatches);
            var endTime = venue_availability.available_until;
            while (time <= endTime)
            {
                var game_end = time.AddMinutes(matchDurationMinutes);
                if (game_end.AddMinutes(setupTimeBetweenMatches) <= endTime)
                {
                    game_times.Add((time, game_end));
                }

                time = time.AddMinutes(matchDurationMinutes + setupTimeBetweenMatches);
            }

            return game_times;
        }
    }
}
