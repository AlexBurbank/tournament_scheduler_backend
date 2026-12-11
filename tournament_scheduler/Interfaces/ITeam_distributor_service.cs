using tournament_scheduler.Models;

namespace tournament_scheduler.Interfaces
{
    public interface ITeam_distributor_service
    {
        List<List<List<Team>>> distribute_teams_by_age_group(List<List<Team>> teams);
    }
}