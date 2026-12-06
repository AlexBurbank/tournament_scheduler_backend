namespace tournament_scheduler.Interfaces
{
    public interface ITeam_distributor_helper_service
    {
        List<List<int>> distribute_teams_evenly(List<int> teams_in_age_group);
    }
}