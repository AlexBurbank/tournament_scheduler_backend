using System.Security.Cryptography.X509Certificates;

namespace tournament_scheduler.Models.Requests
{
    public class Edit_team_request
    {
        public Edit_team_request(string team_name, int coach_id, int age_group_id)
        {
            this.team_name = team_name;
            this.coach_id = coach_id;
            this.age_group_id = age_group_id;
        }

        public string team_name { get; set; }
        public int coach_id { get; set; }
        public int age_group_id { get; set; }
    }
}