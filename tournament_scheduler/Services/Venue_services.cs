using tournament_scheduler.Interfaces;
using tournament_scheduler.Models;

namespace tournament_scheduler.Services
{
    public class Venue_services : IVenue_services
    {
        private readonly IVenueHelperService _venueHelperService;

        public Venue_services(IVenueHelperService venueHelperService)
        {
            _venueHelperService = venueHelperService;
        }

        public List<Game> lay_games_out_into_venues(List<Tournament_venue> venues, List<(int, int)> matchups, int setupTimeBetweenMatches, int matchDurationMinutes = 90)
        {
            List<List<(int, int)>> schedule_by_venue = new List<List<(int, int)>>();
            //var numGamesByVenue = _venueHelperService.Get_number_of_games_by_venue(venueAvailabilities, setupTimeBetweenMatches);

            var schedule = new List<Game>();

            int currentMatchup = 0;
            for (var i = 0; i < venues.Count; i++)
            {
                for (var j = 0; j < venues[i].availability.Count; j++)
                {
                    List<(DateTime, DateTime)> gameTimes = _venueHelperService.get_venue_game_times(venues[i].availability[j], setupTimeBetweenMatches, matchDurationMinutes);

                    foreach (var gameTime in gameTimes)
                    {
                        currentMatchup++;

                        var game = new Game
                        {
                            match_id = currentMatchup,
                            venue_id = venues[i].venue_id,
                            start_time = gameTime.Item1,
                            end_time = gameTime.Item2
                        };

                        schedule.Add(game);
                    }
                }
            }

            if (matchups.Count > currentMatchup)
            {
                throw new Exception("There are more matchups than venue slots");
            }

            return schedule;
        }
    }
}
