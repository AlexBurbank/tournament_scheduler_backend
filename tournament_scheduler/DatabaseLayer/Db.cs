using dotenv.net;
using Npgsql;
using System.Numerics;
using tournament_scheduler.Models;
using tournament_scheduler.Models.Requests;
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
                throw new InvalidOperationException("ConnectionString not found in .env file");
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

                var cmd = new NpgsqlCommand("SELECT * from tournament.vw_tournament_info", conn);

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

                var cmd = new NpgsqlCommand("SELECT * from tournament.vw_teams", conn);

                var reader = await cmd.ExecuteReaderAsync();

                var i = 0;
                while (await reader.ReadAsync())
                {
                    if (i == 0)
                    {
                        get_tournament_teams_response.tournament_id = reader.GetInt32(0);
                    }

                    var team_id = reader.GetInt32(1);
                    var team_name = reader.GetString(2);
                    var coach_id = reader.GetInt32(3);
                    var coach_name = reader.GetString(4);
                    var coach_email = reader.GetString(5);
                    var age_group_id = reader.GetInt32(6);
                    var age_group = reader.GetString(7);
                    var division_id = reader.GetInt32(8);
                    var division_name = reader.GetString(9);

                    teams.Add(new Team(team_id, team_name, coach_id, coach_name, coach_email, age_group_id, age_group, division_id, division_name));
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
            var availability_id = 0;
            var venue_name = "";
            var availability = new List<Venue_availability>();
            var start_date = DateTime.MinValue;
            var end_date = DateTime.MinValue;
            var databaseLines = new List<(int, string, DateTime, DateTime, int, int)>();

            var conn = new NpgsqlConnection(conn_string);

            try
            {
                await conn.OpenAsync();

                var venues_info_cmd = new NpgsqlCommand("SELECT * from tournament.vw_venues ORDER BY venue_name", conn);

                var venue_info_reader = await venues_info_cmd.ExecuteReaderAsync();

                int i = 0;

                while (await venue_info_reader.ReadAsync())
                {
                    venue_name = venue_info_reader.GetString(0);
                    start_date = venue_info_reader.GetDateTime(1);
                    end_date = venue_info_reader.GetDateTime(2);
                    tournament_id = venue_info_reader.GetInt32(3);
                    venue_id = venue_info_reader.GetInt32(4);
                    availability_id = venue_info_reader.GetInt32(5);

                    databaseLines.Add((venue_id, venue_name, start_date, end_date, tournament_id, availability_id));
                }

                var grouped_by_tournament_id_database_lines = databaseLines.GroupBy(line => line.Item5).ToList(); // returns a list of groups grouped by tournament id

                foreach (var group in grouped_by_tournament_id_database_lines)
                {
                    venue_id = group.Key;
                    var first_record_of_group = group.First(); // gets the venue_name
                    var tournament_venue = new Tournament_venue(first_record_of_group.Item1, first_record_of_group.Item2)
                    {
                        availability = group.Select(line => new Venue_availability(line.Item5, line.Item3, line.Item4)).ToList() // adds just the star_date and end_date from the group
                    };

                    get_venues_response.tournament_id = first_record_of_group.Item6;

                    get_venues_response.venues.Add(tournament_venue);
                }

                return get_venues_response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error opening database connection: {ex.Message}");
            }
        }

        public async Task<Edit_team_response> EditTeam(int team_id, Edit_team_request edit_Team_Request)
        {
            var conn = new NpgsqlConnection(conn_string);

            try
            {
                await conn.OpenAsync();

                //var get_team_cmd = new NpgsqlCommand($"SELECT * FROM tournament.vw_teams WHERE team_id = {team_id}", conn);

                //var team_reader = await get_team_cmd.ExecuteReaderAsync();

                //while (await team_reader.ReadAsync())
                //{
                //    var team_name = team_reader.GetString(2);
                //    var coach_id = team_reader.GetInt32(3);
                //    var coach_name = team_reader.GetString(4);
                //    var coach_email = team_reader.GetString(5);
                //    var age_group_id = team_reader.GetInt32(6);
                //    var age_group = team_reader.GetString(7);

                    var update_statement = "UPDATE tournament.teams SET";

                    if (edit_Team_Request.team_name != "")
                    {
                        update_statement = $"{update_statement} team_name =\'{edit_Team_Request.team_name}\'";
                    }

                    if (edit_Team_Request.coach_id != 0)
                    {
                        update_statement = $"{update_statement}, coach_id={edit_Team_Request.coach_id}";
                    }

                    if (edit_Team_Request.age_group_id != 0)
                    {
                        update_statement = $"{update_statement}, age_group_id={edit_Team_Request.age_group_id}";
                    }

                    update_statement = $"{update_statement} WHERE team_id = {team_id}";

                    var update_team_cmd = new NpgsqlCommand(update_statement, conn);
                    //var update_team_cmd = new NpgsqlCommand($"UPDATE tournament.teams SET team_name=\"{team_name}\", coach_id={coach_id}, age_group_id={age_group_id} WHERE team_id = {team_id}", conn);
                    await update_team_cmd.ExecuteReaderAsync();

                await conn.CloseAsync();
                await conn.OpenAsync();

                var get_team_cmd = new NpgsqlCommand($"SELECT * FROM tournament.vw_teams WHERE team_id = {team_id}", conn);
                var get_team_reader = await get_team_cmd.ExecuteReaderAsync();

                while (await get_team_reader.ReadAsync())
                {
                    var team_name = get_team_reader.GetString(2);
                    var coach_id = get_team_reader.GetInt32(3);
                    var coach_name = get_team_reader.GetString(4);
                    var coach_email = get_team_reader.GetString(5);
                    var age_group_id = get_team_reader.GetInt32(6);
                    var age_group = get_team_reader.GetString(7);

                    var team_without_division_info = new Team_without_division_info(team_id, team_name, coach_id, coach_name, coach_email, age_group_id, age_group);

                    return new Edit_team_response("Team updated successfully", team_without_division_info);
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error opening database connection: {ex.Message}");
            }
        }

        public async Task DeleteTeam(int team_id)
        {
            var conn = new NpgsqlConnection(conn_string);

            try
            {
                await conn.OpenAsync();

                var delete_team_cmd = new NpgsqlCommand($"DELETE FROM tournament.teams WHERE team_id = {team_id}", conn);

                await delete_team_cmd.ExecuteReaderAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error opening database connection: {ex.Message}");
            }
        }

        public async Task DeleteTournament(int tournament_id)
        {
            var conn = new NpgsqlConnection(conn_string);

            try
            {
                await conn.OpenAsync();

                var delete_from_teams_table_cmd = new NpgsqlCommand($"DELETE FROM tournament.teams WHERE tournament_id = {tournament_id}", conn);
                var delete_from_venues_table_cmd = new NpgsqlCommand($"DELETE FROM tournament.venues WHERE tournament_id = {tournament_id}", conn);
                var delete_from_tournament_info_table_cmd = new NpgsqlCommand($"DELETE FROM tournament.tournament_info WHERE tournament_id = {tournament_id}", conn);

                await delete_from_teams_table_cmd.ExecuteReaderAsync();
                await delete_from_venues_table_cmd.ExecuteReaderAsync();
                await delete_from_tournament_info_table_cmd.ExecuteReaderAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error opening database connection: {ex.Message}");
            }
        }

        public async Task putSchedule(int tournament_id, List<Game> schedule)
        {
            var conn = new NpgsqlConnection(conn_string);

            tournament_id = 1; // Only doing 1 tournament
            try
            {
                await conn.OpenAsync();

                int match_id = 1;

                var delete_from_matches_table_by_tournament_cmd = new NpgsqlCommand($"DELETE FROM tournament.matches WHERE tournament_id = {tournament_id}", conn);

                await delete_from_matches_table_by_tournament_cmd.ExecuteReaderAsync();

                await conn.CloseAsync();
                await conn.OpenAsync();

                foreach (var game in schedule)
                {
                    var insert_cmd = new NpgsqlCommand(
                        "INSERT INTO tournament.matches (match_id, tournament_id, home_team_id, away_team_id, venue_id, start_time, end_time) " +
                        "VALUES (@match_id, @tournament_id, @home_team_id, @away_team_id, @venue_id, @start_time, @end_time)",
                        conn);
                    insert_cmd.Parameters.AddWithValue("match_id", match_id);
                    insert_cmd.Parameters.AddWithValue("tournament_id", tournament_id);
                    insert_cmd.Parameters.AddWithValue("home_team_id", game.home_team_id);
                    insert_cmd.Parameters.AddWithValue("away_team_id", game.away_team_id);
                    insert_cmd.Parameters.AddWithValue("venue_id", game.venue_id);
                    insert_cmd.Parameters.AddWithValue("start_time", game.start_time);
                    insert_cmd.Parameters.AddWithValue("end_time", game.end_time);

                    await insert_cmd.ExecuteNonQueryAsync();
                    match_id++;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error storing the schedule in the database: {ex.Message}");
            }
        }

        public async Task createTeam(Create_team_request create_Team_Request)
        {
            var conn = new NpgsqlConnection(conn_string);

            try
            {
                await conn.OpenAsync();

                var insert_team_cmd = new NpgsqlCommand($"INSERT INTO tournament.teams VALUES " +
                            $"\"({create_Team_Request.name}\", " +
                            $"{create_Team_Request.coach_id}, " +
                            $"{create_Team_Request.age_group_id}, " +
                            $"{create_Team_Request.division_id})", conn);

                await insert_team_cmd.ExecuteReaderAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error opening database connection: {ex.Message}");
            }
        }

        public async Task updateTeam(int team_id, int division_id, string division_name)
        {
            var conn = new NpgsqlConnection(conn_string);

            try
            {
                await conn.OpenAsync();

                var update_team_cmd = new NpgsqlCommand($"UPDATE tournament.teams SET division_id={division_id} WHERE team_id = {team_id}", conn);
                await update_team_cmd.ExecuteReaderAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error opening database connection: {ex.Message}");
            }
        }

        public async Task<List<Game>> getMatches(int tournament_id)
        {
            var games = new List<Game>();

            var conn = new NpgsqlConnection(conn_string);
            try
            {
                await conn.OpenAsync();

                var cmd = new NpgsqlCommand("SELECT * from tournament.matches", conn);

                var reader = await cmd.ExecuteReaderAsync();

                int i = 0;
                while (await reader.ReadAsync())
                {
                    var game = new Game
                    {
                        match_id = reader.GetInt32(0),
                        home_team_id = reader.GetInt32(2),
                        away_team_id = reader.GetInt32(3),
                        venue_id = reader.GetInt32(4),
                        start_time = reader.GetDateTime(5),
                        end_time = reader.GetDateTime(6)
                    };

                    games.Add(game);

                    i++;
                }

                return games;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error opening database connection: {ex.Message}");
            }
        }

        public async Task<TournamentPageResponse> getTournamentPage(int tournament_id)
        {
            try
            {
                var tournamentVenues = await getTournamentVenueInfo();
                var team_info = await getRegisteredTeams();
                var tournament_Info = await getTournamentInfo();
                var games = await getMatches(tournament_id);

                foreach (var game in games)
                {
                    foreach (var team in team_info.teams)
                    {
                        if (team.team_id == game.home_team_id)
                        {
                            game.home_team_name = team.team_name;
                        }

                        if (team.team_id == game.away_team_id)
                        {
                            game.away_team_name = team.team_name;
                        }
                    }

                    foreach (var venue in tournamentVenues.venues)
                    {
                        if (venue.venue_id == game.venue_id)
                        {
                            game.venue_name = venue.venue_name;
                        }
                    }
                }

                games = games.OrderBy(c => c.start_time).ToList();

                var tournamentPageResponse = new TournamentPageResponse(
                    tournament_Info.tournament_id,
                    tournament_Info.tournament_name,
                    tournament_Info.start_date,
                    tournament_Info.end_date,
                    tournament_Info.scoring_rules,
                    games,
                    tournamentVenues.venues,
                    team_info.teams
                    );

                return tournamentPageResponse;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error trying to create tournament page data: {ex.Message}");
            }
        }
    }
}
