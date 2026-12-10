namespace tournament_scheduler.Models.Requests
{
    public class Create_team_request
    {

        public Create_team_request(string name, int coach_id, int age_group_id, int division_id)
        {
            this.name = name;
            this.coach_id = coach_id;
            this.age_group_id = age_group_id;
            this.division_id = division_id;
        }

        public string name { get; set; }
        public int coach_id { get; set; }
        public int age_group_id { get; set; }
        public int division_id { get; set; }
    }
}