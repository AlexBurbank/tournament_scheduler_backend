using tournament_scheduler.Interfaces;

namespace tournament_scheduler.Services
{
    public class Game_helper_service : IGame_helper_service
    {
        public List<(int, int)> create_games_for_division(List<int> teams)
        {
            // A divisions worth of teams is being passed in and we want to create matchups for that division
            if (teams == null)
            {
                throw new Exception("teams cannot be empty");
            }

            if (teams.Count < 2)
            {
                throw new Exception("There must be at least 2 teams");
            }

            List<int> tempTeamOrder = new List<int>();
            var matchups = new List<(int, int)>();

            if (teams.Count == 5)
            {
                matchups.AddRange(new List<(int, int)> { 
                    (teams[3 - 1], teams[5 - 1]), 
                    (teams[1 - 1], teams[2 - 1]), 
                    (teams[4 - 1], teams[5 - 1]), 
                    (teams[1 - 1], teams[3 - 1]), 
                    (teams[2 - 1], teams[4 - 1]), 
                    (teams[5 - 1], teams[1 - 1]), 
                    (teams[2 - 1], teams[3 - 1]), 
                    (teams[4 - 1], teams[1 - 1]), 
                    (teams[2 - 1], teams[5 - 1]), 
                    (teams[3 - 1], teams[4 - 1]) }); // A very efficient schedule for 5 teams that have to all play each other
            }
            else if (teams.Count == 4)
            {
                matchups.AddRange(new List<(int, int)> { 
                    (teams[1 - 1], teams[2 - 1]), 
                    (teams[3 - 1], teams[4 - 1]), 
                    (teams[1 - 1], teams[3 - 1]), 
                    (teams[2 - 1], teams[4 - 1]), 
                    (teams[1 - 1], teams[4 - 1]), 
                    (teams[2 - 1], teams[3 - 1]) });
            }
            else if (teams.Count == 3)
            {
                matchups.AddRange(new List<(int, int)> { 
                    (teams[1 - 1], teams[2 - 1]), 
                    (teams[1 - 1], teams[3 - 1]), 
                    (teams[2 - 1], teams[3 - 1]) });
            }    

            else
            {
                for (var home = 0; home < teams.Count; home++)
                {
                    for (var away = home + 1; away < teams.Count; away++)
                        matchups.Add((teams[home], teams[away]));
                }
            }

            return matchups;
        }
    }
}
