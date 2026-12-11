namespace tournament_scheduler.Models.Responses
{
    public class Create_schedule_response
    {
        private readonly int tournament_id;
        private readonly string message;
        private readonly int match_count;
        private readonly List<Game> matches;

        public Create_schedule_response(int tournament_id, string successfulMessage, int gameCount, List<Game> schedule)
        {
            this.tournament_id = tournament_id;
            message = successfulMessage;
            match_count = gameCount;
            matches = schedule;
        }
    }
}