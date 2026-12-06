using tournament_scheduler.Interfaces;
using tournament_scheduler.Models;

namespace tournament_scheduler.Services
{
    public class VenueHelperService : IVenueHelperService
    {
        public List<(DateTime, DateTime)> get_venue_game_times(Venue_availability venue_availability, int setupTimeBetweenMatches)
        {
            var game_times = new List<(DateTime, DateTime)>();
            DateTime time = venue_availability.available_from.AddMinutes(setupTimeBetweenMatches);
            var endTime = venue_availability.available_until;
            while (time <= endTime)
            {
                var game_end = time.AddMinutes(90);
                if (game_end.AddMinutes(setupTimeBetweenMatches) <= endTime)
                {
                    game_times.Add((time, game_end));
                }

                time.AddMinutes(90 + setupTimeBetweenMatches);
            }

            return game_times;
        }

        //public List<int> Get_number_of_games_by_venue(List<int> venueAvailabilities, int setupTimeBetweenMatches)
        //{
        //    List<int> numGamesByVenue = new List<int>();

        //    var numGames = 0;
        //    var numMinutes = 0;

        //    foreach (var venueAvailability in venueAvailabilities)
        //    {
        //        numMinutes = venueAvailability - setupTimeBetweenMatches; // For setup before first match
        //        numGames = 0;
        //        while (numMinutes > 0)
        //        {
        //            numMinutes = numMinutes - 90 - setupTimeBetweenMatches;
        //            numGames++;
        //        }

        //        numGamesByVenue.Add(numGames);
        //    }

        //    return numGamesByVenue;
        //}
    }
}
