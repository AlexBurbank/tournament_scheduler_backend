using tournament_scheduler.Interfaces;

namespace tournament_scheduler.Services
{
    public class Game_helper_service : IGame_helper_service
    {
        private readonly Common_helper_service _common_helper_service;
        public Game_helper_service(Common_helper_service common_helper_service)
        {
            _common_helper_service = common_helper_service;
        }

        public List<(int, int)> create_games_for_division(List<int> teams)
        {
            if (teams == null)
            {
                throw new Exception("teams cannot be empty");
            }

            if (teams.Count < 2)
            {
                throw new Exception("There must be at least 2 teams");
            }

            List<string> tempTeamOrder = new List<string>();
            var schedule = new List<(int, int)>();

            if (teams.Count == 5)
            {
                schedule.AddRange(new List<(int, int)> { (3, 5), (1, 2), (4, 5), (1, 3), (2, 4), (5, 1), (2, 3), (4, 1), (2, 5), (3, 4) }); // A very efficient schedule for 5 teams that have to all play each other
            }

            for (int i = 0; i < teams.Count; i++)
            {
                tempTeamOrder = _common_helper_service.rotateArray(tempTeamOrder);

                List<(int, int)> round = _common_helper_service.createRound(tempTeamOrder);
                schedule.AddRange(round);
            }

            return schedule;
        }
    }
}
