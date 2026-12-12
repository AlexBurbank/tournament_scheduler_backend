namespace tournament_scheduler.Models
{
    public class Team_without_division_info
    {
        public Team_without_division_info(int team_id, string team_name, int coach_id, string coach_name, string coach_email, int age_group_id, string age_group)
        {
            this.team_id = team_id;
            this.team_name = team_name;
            this.coach_id = coach_id;
            this.coach_name = coach_name;
            this.coach_email = coach_email;
            this.age_group_id = age_group_id;
            this.age_group = age_group;
        }

        public int team_id { get; set; }
        public string team_name { get; set; }
        public int coach_id { get; set; }
        public string coach_name { get; set; }
        public string coach_email { get; set; }
        public int age_group_id { get; set; }
        public string age_group { get; set; }
    }
}