namespace tournament_scheduler.Models.Responses
{
    public class Get_tournament_teams_response
    {
        public Get_tournament_teams_response()
        {
            tournament_id = 0;
            teams = new List<Team>();
        }

        public int tournament_id { get; set; }
        public List<Team> teams { get; set; }
    }
}
