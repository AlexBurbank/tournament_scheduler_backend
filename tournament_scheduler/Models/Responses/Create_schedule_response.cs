namespace tournament_scheduler.Models.Responses
{
    public class Create_schedule_response
    {
        public int tournament_id { get; }
        public string message { get; }
        public int match_count { get; }
        public List<Game> matches { get; }

        public Create_schedule_response(int tournament_id, string successfulMessage, int gameCount, List<Game> schedule)
        {
            this.tournament_id = tournament_id;
            message = successfulMessage;
            match_count = gameCount;
            matches = schedule;
        }
    }
}