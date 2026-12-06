namespace tournament_scheduler.Models
{
    public class Tournament_venue
    {
        public Tournament_venue(/*int venue_id,*/ string venue_name)
        {
            //this.venue_id = venue_id;
            this.venue_name = venue_name;
            availability = new List<Venue_availability>();
        }

        //public int venue_id { get; set; }
        public string venue_name { get; set; }
        public List<Venue_availability> availability { get; set; }
    }
}
