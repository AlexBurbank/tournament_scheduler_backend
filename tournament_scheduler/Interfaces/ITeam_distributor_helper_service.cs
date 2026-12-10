using tournament_scheduler.Models;

namespace tournament_scheduler.Interfaces
{
    public interface ITeam_distributor_helper_service
    {
        List<List<Team>> distribute_teams_evenly(List<Team> teams_in_age_group);
    }
}