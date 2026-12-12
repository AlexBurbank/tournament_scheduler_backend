namespace tournament_scheduler.Interfaces
{
    public interface IGame_helper_service
    {
        List<(int, int)> create_games_for_division(List<int> teams);
    }
}