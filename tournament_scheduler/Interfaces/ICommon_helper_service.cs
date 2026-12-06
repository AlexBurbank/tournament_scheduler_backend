namespace tournament_scheduler.Interfaces
{
    public interface ICommon_helper_service
    {
        List<(int, int)> createRound(List<string> tempTeamOrder);
        List<string> rotateArray(List<string> tempTeamOrder);
    }
}