using System.Security.Cryptography.X509Certificates;

namespace tournament_scheduler.Models.Requests
{
    public class Edit_team_request
    {
        public Edit_team_request()
        {
            team_name = "";
            coach_id = 0;
            age_group_id = 0;
        }

        public string team_name { get; set; }
        public int coach_id { get; set; }
        public int age_group_id { get; set; }
    }
}