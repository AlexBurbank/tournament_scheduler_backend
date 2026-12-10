using System.Net;
using System.Security.Cryptography.Xml;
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
            var age_groups = new List<List<Team>>();

            var grouped_by_age_group = tournament_teams_Response.teams.GroupBy(age_group => age_group.age_group_id).ToList();
            tournament_teams_Response.teams.Sort((a, b) => a.age_group_id.CompareTo(b.age_group_id));

            foreach (var grouping in grouped_by_age_group)
            {
                var teamsByAgeGroup = new List<int>();
                var age_group = grouping.Select(team => team).ToList(); // adds just the star_date and end_date from the group
                age_groups.Add(age_group);
            }

            var evenly_distributed_teams = _team_Distributor_Service.distribute_teams_by_age_group(age_groups);

            var evenly_distributed_teams_just_team_ids = new List<List<List<int>>>();

            foreach (var age_group in evenly_distributed_teams)
            {
                var age_group_just_team_ids = new List<List<int>>();
                foreach (var divisions in age_group)
                {
                    var division_just_team_ids = new List<int>();
                    foreach (var team in divisions)
                    {
                        division_just_team_ids.Add(team.team_id);
                    }

                    age_group_just_team_ids.Add(division_just_team_ids);
                }

                evenly_distributed_teams_just_team_ids.Add(age_group_just_team_ids);
            }

            foreach (var age_group in evenly_distributed_teams)
            {
                foreach (var divisions in age_group)
                {
                    foreach (var team in divisions)
                    {
                        // Division_id and division_name can be null but if they are, put 0 and "" respectively. Division_id and division_name are not null here
                        await _db.updateTeam(team.team_id, team.division_id ?? 0, team.division_name ?? ""); // need the put the division info in because at this point division info is not there.
                    }
                }
            }

            var games = _games_service.createAllGames(evenly_distributed_teams_just_team_ids);
            var matchups = _games_service.interweaveGames(games);
            var venueInfo = await _db.getTournamentVenueInfo();
            var tentitive_schedule = _venue_Services.lay_games_out_into_venues(venueInfo.venues, matchups, tournament_details.Schedule_settings.buffer_minutes); // comes from details

            var populationMatchups = matchups;
            var issues = new List<(int, int)>();
            var schedule = new List<Game>();
            for (int reshuffleIndex = 0; reshuffleIndex < 20; reshuffleIndex++)
            {
                (schedule, issues) = _schedule_populator_service.populate_schedule_with_teams(tentitive_schedule, populationMatchups);
                if (issues.Count == 0)
                {
                    return schedule;
                }

                // Need to resuffle the matchups if there are issues
                populationMatchups = _games_service.scramble_matchups(populationMatchups);
            }

            throw new Exception($"Cannot create schedule! Tried to scramble the matchups 20 times and could not create a schedule\n\n{schedule}\n\n{issues}");
        }
    }
}
