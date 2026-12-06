using tournament_scheduler.Interfaces;

namespace tournament_scheduler.Services
{
    public class Team_distributor_helper_service : ITeam_distributor_helper_service
    {
        public List<List<int>> distribute_teams_evenly(List<int> teams_in_age_group)
        {
            var divisions = new List<List<int>>();
            var division_lengths = new List<int>();

            var three_team_division_fit_remainder = teams_in_age_group.Count % 3;
            var four_team_division_fit_remainder = teams_in_age_group.Count % 4;
            var five_team_division_fit_remainder = teams_in_age_group.Count % 5;

            if (four_team_division_fit_remainder == 0) // divisions of 4 are preferred
            {
                return divisions;
            }
            else if (five_team_division_fit_remainder == 0)
            {
                return divisions;
            }
            else if (three_team_division_fit_remainder == 0)
            {
                return divisions;
            }

            var num_4_team_divisions = teams_in_age_group.Count / 4; // Will round down automatically so any remainder will not matter. If there is a remainder of 3, that will be its own team and I add 1 later
            if (four_team_division_fit_remainder > 0) // Want as many 4 team divisions as possible
            {
                while (four_team_division_fit_remainder > 0)
                {
                    division_lengths.Add(4);
                }

                var lastIndex = division_lengths.Count - 1;


                if (four_team_division_fit_remainder == 1)
                {
                    division_lengths.RemoveAt(lastIndex);
                    division_lengths.Add(5); // Replace 1 4 team division with a 5 team division
                }

                if (four_team_division_fit_remainder == 2)
                {
                    division_lengths.RemoveAt(lastIndex);
                    division_lengths.RemoveAt(lastIndex);
                    division_lengths.AddRange(new List<int> { 5, 5 }); // Replace the 2 4 team divisions with 2 5's
                }

                if (four_team_division_fit_remainder == 3)
                {
                    num_4_team_divisions++;
                    division_lengths.Add(3); // An extra division with 3 teams is better than 3 divisions of 5 teams
                }
            }

            foreach (var division_length in division_lengths)
            {
                var teams_in_division = new List<int>();
                teams_in_division.AddRange(teams_in_age_group.GetRange(0, division_length));
                teams_in_age_group.RemoveRange(0, division_length); // I want to start adding to a new division from the start
                divisions.Add(teams_in_division);
            }

            return divisions;
        }

    }
}
