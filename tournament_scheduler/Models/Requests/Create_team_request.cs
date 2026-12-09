namespace tournament_scheduler.Models.Requests
{
    public class Create_team_request
    {

        public Create_team_request(string name, int coach_id, int age_group_id, int division_id)
        {
            _name = name;
            _coach_id = coach_id;
            _age_group_id = age_group_id;
            _division_id = division_id;
        }

        public string _name { get; set; }
        public int _coach_id { get; set; }
        public int _age_group_id { get; set; }
        public int _division_id { get; set; }
    }
}