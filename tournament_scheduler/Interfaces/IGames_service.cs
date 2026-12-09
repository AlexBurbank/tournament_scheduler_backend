namespace tournament_scheduler.Interfaces
{
    public interface IGames_service
    {
        List<List<List<(int, int)>>> createAllGames(List<List<List<int>>> teams);
        List<(int, int)> interweaveGames(List<List<List<(int, int)>>> ganes);
        List<(int, int)> scramble_matchups(List<(int, int)> populationMatchups);
    }
}