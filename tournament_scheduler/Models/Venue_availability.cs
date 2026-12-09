namespace tournament_scheduler.Models
{
    public class Venue_availability
    {
        public Venue_availability(int availability_id, DateTime available_from, DateTime available_until)
        {
            this.availability_id = availability_id;
            this.available_from = available_from;
            this.available_until = available_until;
        }
        
        public int availability_id { get; set; }
        public DateTime available_from { get; set; }
        public DateTime available_until { get; set; }
    }
}
