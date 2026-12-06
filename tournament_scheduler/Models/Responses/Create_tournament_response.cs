using System.Text.RegularExpressions;

namespace tournament_scheduler.Models.Responses
{
    public class Create_tournament_response
    {
        public Create_tournament_response()
        {
            tournament_id = 0;
            message = string.Empty;
            selected_team_count = 0;
            match_count = 0;
            matches = new List<match>();
        }

        public int tournament_id { get; set; }
        public string message { get; set; }
        public int selected_team_count { get; set; }
        public int match_count { get; set; }
        public List<match> matches { get; set; }
    }
}
