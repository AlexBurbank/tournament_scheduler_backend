namespace tournament_scheduler.Interfaces
{
    public interface ITeam_distributor_service
    {
        List<List<List<int>>> distribute_teams_by_age_group(List<List<int>> teams);
    }
}