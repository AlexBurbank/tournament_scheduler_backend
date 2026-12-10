using tournament_scheduler.Models;

namespace tournament_scheduler.Models.Responses
{
    public class TournamentPageResponse
    {
        public int tournament_id { get; set; }
        public string tournament_name { get; set; }
        public DateTime start_date { get; set; }
        public DateTime end_date { get; set; }
        public List<Scoring_rule> scoring_rules { get; set; }
        public List<Game> matches { get; set; }
        public List<Tournament_venue> venues { get; set; }
        public List<Team> teams { get; set; }

        public TournamentPageResponse(int tournament_id, string tournament_name, DateTime start_date, DateTime end_date, List<Scoring_rule> scoring_rules, List<Game> matches, List<Tournament_venue> venues, List<Team> teams)
        {
        this.tournament_id = tournament_id;
        this.tournament_name = tournament_name;
        this.start_date = start_date;
        this.end_date = end_date;
        this.scoring_rules = scoring_rules;
        this.matches = matches;
        this.venues = venues;
        this.teams = teams;
        }
    }
}
