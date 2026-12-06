using System.Net;
using tournament_scheduler.DatabaseLayer;
using tournament_scheduler.Interfaces;
using tournament_scheduler.Models;
using tournament_scheduler.Models.Requests;
using tournament_scheduler.Models.Responses;

namespace tournament_scheduler.Services
{
    public class Schedule_creation_services : ISchedule_creation_services
    {
        private readonly IDb _db;
        private readonly IGames_service _games_service;
        private readonly ITeam_distributor_service _team_Distributor_Service;
        private readonly IVenue_services _venue_Services;
        private readonly ISchedule_populator_service _schedule_populator_service;

        public Schedule_creation_services(IDb db, IGames_service games_service, ITeam_distributor_service team_Distributor_Service, IVenue_services venue_Services, ISchedule_populator_service schedule_Populator_Service)
        {
            _db = db;
            _games_service = games_service;
            _team_Distributor_Service = team_Distributor_Service;
            _venue_Services = venue_Services;
            _schedule_populator_service = schedule_Populator_Service;
        }

        public async Task<List<Game>> create_schedule(Create_tournament_request tournament_details)
        {
            // Get coaches
            // Details?

            var tournament_teams_Response = await _db.getRegisteredTeams();
            var age_groups = new List<List<int>>();

            var grouped_by_age_group = tournament_teams_Response.teams.GroupBy(age_group => age_group.age_group_id).ToList();
            tournament_teams_Response.teams.Sort((a, b) => a.age_group_id.CompareTo(b.age_group_id));

            foreach (var grouping in grouped_by_age_group)
            {
                var teamsByAgeGroup = new List<int>();
                var age_group = grouping.Select(team => team.team_id).ToList(); // adds just the star_date and end_date from the group
                age_groups.Add(age_group);
            }

            var evenly_distributed_teams = _team_Distributor_Service.distribute_teams_by_age_group(age_groups); // Need to fix database
            var games = _games_service.createAllGames(evenly_distributed_teams);
            var matchups = _games_service.interweaveGames(games);
            var venueInfo = await _db.getTournamentVenueInfo();
            var tentitive_schedule = _venue_Services.lay_games_out_into_venues(venueInfo.venues, matchups, tournament_details.Schedule_settings.buffer_minutes); // comes from details
            var schedule = _schedule_populator_service.populate_schedule_with_teams(tentitive_schedule, matchups);

            return schedule;
        }
    }
}
