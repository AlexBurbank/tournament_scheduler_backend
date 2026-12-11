namespace tournament_scheduler.Models.Responses
{
    public class Create_schedule_response
    {
        public int tournament_id { get; set; }
        public string message { get; set; }
        public int match_count { get; set; }
        public List<Game> matches { get; set; }

        public Create_schedule_response(int tournament_id, string successfulMessage, int gameCount, List<Game> schedule)
        {
            this.tournament_id = tournament_id;
            message = successfulMessage;
            match_count = gameCount;
            matches = schedule;
        }
    }
}