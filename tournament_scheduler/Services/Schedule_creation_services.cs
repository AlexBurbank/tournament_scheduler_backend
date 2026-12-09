using tournament_scheduler.DatabaseLayer;
using tournament_scheduler.Interfaces;
using tournament_scheduler.Models;
using tournament_scheduler.Models.Requests;

namespace tournament_scheduler.Services
{
    public class Schedule_creation_services : ISchedule_creation_services
    {
        private readonly IDb _db;
        private readonly IGames_service _games_service;
        private readonly IVenue_services _venue_services;

        public Schedule_creation_services(IDb db, IGames_service games_service, IVenue_services venue_services)
        {
            _db = db;
            _games_service = games_service;
            _venue_services = venue_services;
        }

        public async Task<List<Game>> create_schedule(int tournament_id, Create_tournament_request tournament_details)
        {
            // The save procedure registers the selected teams after validating the schedule.
            var teams = await _db.getRegisteredTeams(tournament_id, includeAllTeams: true)
                ?? throw new KeyNotFoundException("Tournament not found.");
            var teamIds = tournament_details.Team_ids.ToHashSet();
            var selectedTeams = teams.teams.Where(team => teamIds.Contains(team.team_id)).ToList();
            if (selectedTeams.Count != teamIds.Count || selectedTeams.Count < 2)
                throw new ArgumentException("Select at least two existing teams.");

            var groups = selectedTeams.GroupBy(team => team.age_group_id)
                .OrderBy(group => group.Key)
                .Select(group => group.Select(team => team.team_id).Order().ToList())
                .ToList();
            if (groups.Any(group => group.Count < 2))
                throw new ArgumentException("Select at least two teams in each chosen age group.");

            // The save procedure assigns one division per selected age group.
            var divisions = groups.Select(group => new List<List<int>> { group }).ToList();
            var matchups = _games_service.interweaveGames(_games_service.createAllGames(divisions));

            var venueInfo = await _db.getTournamentVenueInfo(tournament_id)
                ?? throw new KeyNotFoundException("Tournament not found.");
            var venueIds = tournament_details.Venue_ids.ToHashSet();
            var venues = venueInfo.venues.Where(venue => venueIds.Contains(venue.venue_id)).ToList();
            if (venues.Count != venueIds.Count || venues.Count == 0)
                throw new ArgumentException("Select venues with availability for this tournament.");

            var settings = tournament_details.Schedule_settings;
            var slots = _venue_services.lay_games_out_into_venues(
                venues, matchups, settings.buffer_minutes, settings.match_duration_minutes);
            var schedule = new List<Game>();
            var teamReadyAt = new Dictionary<int, DateTime>();
            var venueReadyAt = new Dictionary<int, DateTime>();

            // Fill slots in time order, keeping each team’s rest period and venue’s turnaround time.
            foreach (var slot in slots.OrderBy(slot => slot.start_time).ThenBy(slot => slot.venue_id))
            {
                if (slot.start_time < venueReadyAt.GetValueOrDefault(slot.venue_id))
                    continue;

                var index = matchups.FindIndex(matchup =>
                    slot.start_time >= teamReadyAt.GetValueOrDefault(matchup.Item1) &&
                    slot.start_time >= teamReadyAt.GetValueOrDefault(matchup.Item2));
                if (index < 0)
                    continue;

                (slot.home_team_id, slot.away_team_id) = matchups[index];
                var readyAt = slot.end_time.AddMinutes(settings.minimum_rest_minutes);
                teamReadyAt[slot.home_team_id] = readyAt;
                teamReadyAt[slot.away_team_id] = readyAt;
                venueReadyAt[slot.venue_id] = slot.end_time.AddMinutes(settings.buffer_minutes);
                schedule.Add(slot);
                matchups.RemoveAt(index);
                if (matchups.Count == 0)
                    return schedule;
            }

            throw new InvalidOperationException("There was not enough venue availability for a complete schedule.");
        }
    }
}
