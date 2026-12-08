using tournament_scheduler.Interfaces;
using tournament_scheduler.Models;

namespace tournament_scheduler.Services
{
    public class Team_distributor_service : ITeam_distributor_service
    {
        private readonly ITeam_distributor_helper_service _team_distributor_helper_service;

        public Team_distributor_service(ITeam_distributor_helper_service team_Distributor_Helper_Service)
        {
            _team_distributor_helper_service = team_Distributor_Helper_Service;
        }

        public List<List<List<Team>>> distribute_teams_by_age_group(List<List<Team>> teams)
        {
            var organized_teams = new List<List<List<Team>>>();
            foreach (var ageGroup in teams)
            {
                organized_teams.Add(_team_distributor_helper_service.distribute_teams_evenly(ageGroup));
            }

            return organized_teams;
        }
    }
}
