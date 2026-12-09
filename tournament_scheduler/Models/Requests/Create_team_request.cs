namespace tournament_scheduler.Models.Requests
{
    public class Create_team_request
    {

        public string _name { get; set; } = "";
        public int _coach_id { get; set; }
        public int _age_group_id { get; set; }
        public int? _division_id { get; set; }
    }
}