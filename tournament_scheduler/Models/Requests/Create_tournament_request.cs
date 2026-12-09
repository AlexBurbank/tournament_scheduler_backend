namespace tournament_scheduler.Models.Requests
{
    public class Create_tournament_request
    {
        public Create_tournament_request()
        {
            Team_ids = Array.Empty<int>();
            Venue_ids = Array.Empty<int>();
            Schedule_settings = new Schedule_settings();
        }
        // When populated, the route ID identifies the template for a new tournament.
        public string? Tournament_name { get; set; }
        public int[] Team_ids { get; set; }
        public int[] Venue_ids { get; set; }
        public Schedule_settings Schedule_settings { get; set; }
    }
}
 