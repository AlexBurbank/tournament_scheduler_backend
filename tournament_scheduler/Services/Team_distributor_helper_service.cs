using tournament_scheduler.Interfaces;
using tournament_scheduler.Models;

namespace tournament_scheduler.Services
{
    public class Team_distributor_helper_service : ITeam_distributor_helper_service
    {
        public List<List<Team>> distribute_teams_evenly(List<Team> teams_in_age_group)
        {
            if (teams_in_age_group.Count < 3)
            {
                throw new Exception("Must have at least 3 teams in an age group");
            }

            var divisions = new List<List<Team>>();

            var three_team_division_fit_remainder = teams_in_age_group.Count % 3;
            var five_team_division_fit_remainder = teams_in_age_group.Count % 5;

            if (five_team_division_fit_remainder == 0)
            {
                for (int i = 0; i < teams_in_age_group.Count; i += 5)
                {
                    var division = new List<Team>();
                    teams_in_age_group[i].division_id = i + 1;
                    teams_in_age_group[i + 1].division_id = i + 1;
                    teams_in_age_group[i + 2].division_id = i + 1;
                    teams_in_age_group[i + 3].division_id = i + 1;
                    teams_in_age_group[i + 4].division_id = i + 1;

                    division.Add(teams_in_age_group[i]);
                    division.Add(teams_in_age_group[i + 1]);
                    division.Add(teams_in_age_group[i + 2]);
                    division.Add(teams_in_age_group[i + 3]);
                    division.Add(teams_in_age_group[i + 4]);

                    divisions.Add(division);
                }
                return divisions;
            }
            else if (three_team_division_fit_remainder == 0)
            {
                for (int i = 0; i < teams_in_age_group.Count; i += 3)
                {
                    var division = new List<Team>();
                    teams_in_age_group[i].division_id = i + 1;
                    teams_in_age_group[i + 1].division_id = i + 1;
                    teams_in_age_group[i + 2].division_id = i + 1;

                    division.Add(teams_in_age_group[i]);
                    division.Add(teams_in_age_group[i + 1]);
                    division.Add(teams_in_age_group[i + 2]);

                    divisions.Add(division);
                }
                return divisions;
            }

            // teams not divisible by 3 or 5
            if (teams_in_age_group.Count == 4)
            {
                // If small number of teams, just 1 division
                var division = new List<Team>();

                for (var i = 0; i < teams_in_age_group.Count; i++)
                {
                    teams_in_age_group[i].division_id = i + 1;
                    division.Add(teams_in_age_group[i]);
                }

                divisions.Add(division);
            }
            else
            {
                var teamIndex = 0;

                // Grab groups of 4 teams
                while (teamIndex + 4 <= teams_in_age_group.Count)
                {
                    var division = new List<Team>();

                    teams_in_age_group[teamIndex].division_id = teamIndex + 1;
                    teams_in_age_group[teamIndex + 1].division_id = teamIndex + 1;
                    teams_in_age_group[teamIndex + 2].division_id = teamIndex + 1;
                    teams_in_age_group[teamIndex + 3].division_id = teamIndex + 1;

                    division.Add(teams_in_age_group[teamIndex]);
                    division.Add(teams_in_age_group[teamIndex + 1]);
                    division.Add(teams_in_age_group[teamIndex + 2]);
                    division.Add(teams_in_age_group[teamIndex + 3]);

                    divisions.Add(division);

                    teamIndex = teamIndex + 4;
                }

                // Handling remainders
                var numRemainders = teams_in_age_group.Count - teamIndex;

                if (numRemainders == 3)
                {
                    var division = new List<Team>();

                    teams_in_age_group[teamIndex].division_id = teamIndex + 1;
                    teams_in_age_group[teamIndex + 1].division_id = teamIndex + 1;
                    teams_in_age_group[teamIndex + 2].division_id = teamIndex + 1;

                    division.Add(teams_in_age_group[teamIndex]);
                    division.Add(teams_in_age_group[teamIndex + 1]);
                    division.Add(teams_in_age_group[teamIndex + 2]);

                    divisions.Add(division);

                }
                else if (numRemainders == 2)
                {
                    teams_in_age_group[teamIndex].division_id = teamIndex + 1;
                    teams_in_age_group[teamIndex + 1].division_id = teamIndex + 1;

                    divisions[0].Add(teams_in_age_group[teamIndex]);
                    divisions[1].Add(teams_in_age_group[teamIndex + 1]);
                }
                else if (numRemainders == 1)
                {
                    teams_in_age_group[teamIndex].division_id = teamIndex + 1;

                    divisions[0].Add(teams_in_age_group[teamIndex]);
                }
            }

            return divisions;
        }
        //public List<List<int>> distribute_teams_evenly1(List<int> teams_in_age_group)
        //{
        //    var divisions = new List<List<int>>();
        //    var division_lengths = new List<int>();

        //    var three_team_division_fit_remainder = teams_in_age_group.Count % 3;
        //    var four_team_division_fit_remainder = teams_in_age_group.Count % 4;
        //    var five_team_division_fit_remainder = teams_in_age_group.Count % 5;

         

        //    if (four_team_division_fit_remainder == 0) // divisions of 4 are preferred
        //    {
        //        for (int i = 0; i < teams_in_age_group.Count; i+=4)
        //        {
        //            var division = new List<int>();
        //            division.Add(teams_in_age_group[i]);
        //            division.Add(teams_in_age_group[i + 1]);
        //            division.Add(teams_in_age_group[i + 2]);
        //            division.Add(teams_in_age_group[i + 3]);

        //            divisions.Add(division);
        //        }
        //        return divisions;
        //    }
        //    else if (five_team_division_fit_remainder == 0)
        //    {
        //        for (int i = 0; i < teams_in_age_group.Count; i+=5)
        //        {
        //            var division = new List<int>();
        //            division.Add(teams_in_age_group[i]);
        //            division.Add(teams_in_age_group[i + 1]);
        //            division.Add(teams_in_age_group[i + 2]);
        //            division.Add(teams_in_age_group[i + 3]);
        //            division.Add(teams_in_age_group[i + 4]);

        //            divisions.Add(division);
        //        }
        //        return divisions;
        //    }
        //    else if (three_team_division_fit_remainder == 0)
        //    {
        //        for (int i = 0; i < teams_in_age_group.Count; i += 3)
        //        {
        //            var division = new List<int>();
        //            division.Add(teams_in_age_group[i]);
        //            division.Add(teams_in_age_group[i + 1]);
        //            division.Add(teams_in_age_group[i + 2]);

        //            divisions.Add(division);
        //        }
        //        return divisions;
        //    }

        //    var num_4_team_divisions = teams_in_age_group.Count / 4; // Will round down automatically so any remainder will not matter. If there is a remainder of 3, that will be its own team and I add 1 later
        //    if (four_team_division_fit_remainder > 0) // Want as many 4 team divisions as possible
        //    {
        //        var currentTeamIndex = 0;


        //        while (currentTeamIndex < teams_in_age_group.Count)
        //        {
        //            division_lengths.Add(4);
        //            numTeamsRemaining = numTeamsRemaining + 4;
        //        }

        //        var lastIndex = division_lengths.Count - 1;

        //        if (numTeamsRemaining == 1)
        //        {
        //            division_lengths.RemoveAt(lastIndex);
        //            division_lengths.Add(5); // Replace 1 4 team division with a 5 team division
        //        }

        //        if (numTeamsRemaining == 2)
        //        {
        //            division_lengths.RemoveAt(lastIndex);
        //            division_lengths.RemoveAt(lastIndex);
        //            division_lengths.AddRange(new List<int> { 5, 5 }); // Replace the 2 4 team divisions with 2 5's
        //        }

        //        if (numTeamsRemaining == 3)
        //        {
        //            num_4_team_divisions++;
        //            division_lengths.Add(3); // An extra division with 3 teams is better than 3 divisions of 5 teams
        //        }
        //    }

        //    var team_to_insert_index = 0;
        //    foreach (var division_length in division_lengths)
        //    {

        //        var teams_in_division = new List<int>();
        //        teams_in_division.AddRange(teams_in_age_group.GetRange(team_to_insert_index, division_length));
        //        divisions.Add(teams_in_division);
        //        team_to_insert_index = team_to_insert_index + division_length;
        //    }

        //    return divisions;
        //}

    }
}
