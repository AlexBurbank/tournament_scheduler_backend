namespace tournament_scheduler.Models.Responses
{
    public class Edit_team_response
    {
        private readonly string _successful;
        private readonly Team_without_division_info _updated_team;

        public Edit_team_response(string successful, Team_without_division_info updated_team)
        {
            _successful = successful;
            _updated_team = updated_team;
        }
    }
}