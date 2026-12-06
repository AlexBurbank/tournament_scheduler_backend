using dotenv.net;
using Npgsql;
using tournament_scheduler.Models;
using tournament_scheduler.Models.Responses;

namespace tournament_scheduler.DatabaseLayer
{
    public class Db : IDb
    {
        private readonly string conn_string;

        public Db()
        {
            DotEnv.Load();

            // Read variables from .env without modifying the system environment
            var envVars = DotEnv.Read();

            if (!envVars.ContainsKey("ConnectionString"))
            {
                throw new InvalidOperationException("ConnectionString not found in .env file.");
            }

            conn_string = envVars["ConnectionString"];
        }

        public async Task<Tournament_info> getTournamentInfo()
        {
            var tournament_id = 0;
            var tournament_name = "";
            var start_date = DateTime.MinValue;
            var end_date = DateTime.MinValue;
            var scoring_rules = new List<Scoring_rule>();

            var conn = new NpgsqlConnection(conn_string);
            try
            {
                await conn.OpenAsync();

                var cmd = new NpgsqlCommand("SELECT * from vw_tournaments_info", conn);

                var reader = await cmd.ExecuteReaderAsync();

                int i = 0;
                while (await reader.ReadAsync())
                {
                    if (i == 0)
                    {
                        tournament_id = reader.GetInt32(0);
                        tournament_name = reader.GetString(1);
                        start_date = reader.GetDateTime(2);
                        end_date = reader.GetDateTime(3);
                    }
                    scoring_rules.Add(new Scoring_rule(point_name: reader.GetString(4), point_value: reader.GetInt32(5)));

                    i++;
                }

                return new Tournament_info(tournament_id,
                    tournament_name,
                    start_date,
                    end_date,
                    scoring_rules);
            } catch (Exception ex)
            {
                throw new Exception($"Error opening database connection: {ex.Message}");
            }
        }
        public async Task<Get_tournament_teams_response> getRegisteredTeams()
        {
            var get_tournament_teams_response = new Get_tournament_teams_response();
            var teams = new List<Team>();
            var conn = new NpgsqlConnection(conn_string);

            try
            {
                await conn.OpenAsync();

                var cmd = new NpgsqlCommand("SELECT * from vw_teams", conn);

                var reader = await cmd.ExecuteReaderAsync();

                var i = 0;
                while (await reader.ReadAsync())
                {
                    if (i == 0)
                    {
                        get_tournament_teams_response.tournament_id = reader.GetInt32(0);
                    }

                    teams.Add(new Team(reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2), reader.GetString(3), reader.GetInt32(4), reader.GetString(5), reader.GetInt32(6), reader.GetString(7)));
                    i++;
                }

                get_tournament_teams_response.teams = teams;

                return get_tournament_teams_response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error opening database connection: {ex.Message}");
            }
        }

        public async Task<Get_venues_response> getTournamentVenueInfo()
        {
            var get_venues_response = new Get_venues_response();
            var tournament_id = 0;
            var venue_id = 0;
            var venue_name_entry = "";
            var availability = new List<Venue_availability>();
            var start_date = DateTime.MinValue;
            var end_date = DateTime.MinValue;
            var databaseLines = new List<(int, string, DateTime, DateTime)>();

            var conn = new NpgsqlConnection(conn_string);

            try
            {
                await conn.OpenAsync();

                var tournament_info_cmd = new NpgsqlCommand("SELECT DISTINCT tournament_id from vw_tournament_info", conn);
                var venues_info_cmd = new NpgsqlCommand("SELECT * from vw_venues ORDER BY venue_name", conn);

                var tournament_info_reader = await tournament_info_cmd.ExecuteReaderAsync();
                var venue_info_reader = await venues_info_cmd.ExecuteReaderAsync();

                int i = 0;

                while (await tournament_info_reader.ReadAsync())
                {
                    tournament_id = tournament_info_reader.GetInt32(0);
                }
                get_venues_response.tournament_id = tournament_id;

                while (await venue_info_reader.ReadAsync())
                {
                    venue_id = venue_info_reader.GetInt32(0);
                    venue_name_entry = venue_info_reader.GetString(0);
                    start_date = venue_info_reader.GetDateTime(1);
                    end_date = venue_info_reader.GetDateTime(2);

                    databaseLines.Add((venue_id, venue_name_entry, start_date, end_date));
                }

                var grouped_database_lines = databaseLines.GroupBy(line => line.Item1).ToList(); // returns a list of groups grouped by venue name

                foreach (var group in grouped_database_lines)
                {
                    venue_id = group.Key;
                    var venue_name = group.Select(line => line.Item2).ToList()[0]; // adds just the star_date and end_date from the group
                    var tournament_venue = new Tournament_venue(venue_id, venue_name)
                    {
                        availability = group.Select(line => new Venue_availability(line.Item3, line.Item4)).ToList() // adds just the star_date and end_date from the group
                    };

                    get_venues_response.venues.Add(tournament_venue);
                }

                foreach (var (id, name, startDate, endDate) in databaseLines)
                {
                    availability.Add(new Venue_availability(startDate, endDate));
                    var tournament_venue = new Tournament_venue(id, name);
                    get_venues_response.venues.Add(tournament_venue);

                    i++;
                }

                return get_venues_response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error opening database connection: {ex.Message}");
            }
        }
    }
}
