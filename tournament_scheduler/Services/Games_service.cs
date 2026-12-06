using tournament_scheduler.Interfaces;

namespace tournament_scheduler.Services
{
    public class Games_service : IGames_service
    {
        private readonly Game_helper_service _game_helper_service;
        public Games_service(Game_helper_service game_Helper_Service)
        {
            _game_helper_service = game_Helper_Service;
        }
        public List<List<List<(int, int)>>> createAllGames(List<List<List<int>>> teams)
        {
            var all_games = new List<List<List<(int, int)>>>();

            for (int i = 0; i < teams.Count; i++)
            {
                for (int j = 0; j < teams[i].Count; j++) // Division count in each age group
                {
                    var division_schedule = _game_helper_service.create_games_for_division(teams[i][j]);

                    all_games[i].Add(division_schedule);
                }
            }

            return all_games;
        }

        public List<(int, int)> interweaveGames(List<List<List<(int, int)>>> games)
        {
            var schedule = new List<(int, int)>();

            for (int i = 0; i < games.Count; i++)
            {
                for (int j = 0; j < games[i].Count; j++) // Division count in each age group
                {
                    for (int k = 0; k < games[i][j].Count; k++) // Match count in each division
                    {
                        schedule.Add(games[k][j][i]); // Interweaving of games
                    }
                }
            }

            return schedule;
        }
    }
}
