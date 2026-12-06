using tournament_scheduler.Interfaces;

namespace tournament_scheduler.Services
{
    public class Common_helper_service : ICommon_helper_service
    {
        public List<string> rotateArray(List<string> tempTeamOrder)
        {
            var firstTeam = tempTeamOrder.ElementAt(0);
            tempTeamOrder.RemoveAt(0);

            var secondTeam = tempTeamOrder.ElementAt(0);
            tempTeamOrder.RemoveAt(0);

            tempTeamOrder.Add(secondTeam);
            tempTeamOrder.Insert(0, firstTeam);

            return tempTeamOrder;
        }

        public List<(int, int)> createRound(List<string> tempTeamOrder)
        {
            var round = new List<(int, int)>();
            var numTeams = tempTeamOrder.Count;

            if (numTeams < 2)
            {
                throw new Exception("There must be a least 2 teams to create a schedule");
            }

            if (numTeams == 4) // A division with 3 teams will not have 2 first teams
            {
                round.Add((0, 1));
            }

            round.Add((numTeams - 2, numTeams - 1));

            return round;
        }
    }
}
