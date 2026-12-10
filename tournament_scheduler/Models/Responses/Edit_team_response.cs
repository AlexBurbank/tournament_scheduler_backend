namespace tournament_scheduler.Models.Responses
{
    public class Edit_team_response
    {
        private readonly string successful;
        private readonly Team_without_division_info updated_team;

        public Edit_team_response(string successful, Team_without_division_info updated_team)
        {
            this.successful = successful;
            this.updated_team = updated_team;
        }
    }
}