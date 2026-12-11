namespace tournament_scheduler.Models.Responses
{
    public class Get_venues_response
    {
        public Get_venues_response()
        {
            tournament_id = 0;
            venues = new List<Tournament_venue>();
        }

        public int tournament_id { get; set; }
        public List<Tournament_venue> venues { get; set; }
    }
}
