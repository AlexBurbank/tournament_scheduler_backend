using dotenv.net;
using Npgsql;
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

        public async Task<Tournament_info?> getTournamentInfo(int tournament_id)
        {
            const string sql = """
                SELECT tournament_name, start_date, end_date, point_name, point_value
                FROM final_project.vw_tournament_info
                WHERE tournament_id = @tournament_id
                ORDER BY point_name
                """;
            await using var conn = new NpgsqlConnection(conn_string);
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("tournament_id", tournament_id);
            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            var scoring_rules = new List<Scoring_rule>();
            var info = new Tournament_info(tournament_id, reader.GetString(0),
                reader.GetDateTime(1), reader.GetDateTime(2), scoring_rules);
            do
            {
                if (!reader.IsDBNull(3) && !reader.IsDBNull(4))
                    scoring_rules.Add(new Scoring_rule(reader.GetString(3), reader.GetInt32(4)));
            }
            while (await reader.ReadAsync());

            return info;
        }

        public async Task<Get_tournament_teams_response?> getRegisteredTeams(int tournament_id)
        {
            const string sql = """
                SELECT v.team_id, v.team_name, v.coach_id, v.coach_name, v.coach_email,
                       v.age_group_id, v.age_group, v.division_id, v.division_name
                FROM final_project.tournaments t
                LEFT JOIN final_project.vw_teams v USING (tournament_id)
                WHERE t.tournament_id = @tournament_id
                ORDER BY v.team_name, v.team_id
                """;
            await using var conn = new NpgsqlConnection(conn_string);
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("tournament_id", tournament_id);
            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            var response = new Get_tournament_teams_response { tournament_id = tournament_id };
            do
            {
                if (!reader.IsDBNull(0))
                {
                    response.teams.Add(new Team(reader.GetInt32(0), reader.GetString(1),
                        reader.GetInt32(2), reader.GetString(3), reader.GetString(4),
                        reader.GetInt32(5), reader.GetString(6),
                        reader.IsDBNull(7) ? 0 : reader.GetInt32(7),
                        reader.IsDBNull(8) ? string.Empty : reader.GetString(8)));
                }
            }
            while (await reader.ReadAsync());

            return response;
        }

        public async Task<Get_venues_response?> getTournamentVenueInfo(int tournament_id)
        {
            const string sql = """
                SELECT a.venue_id, v.venue_name, a.available_from, a.available_until
                FROM final_project.tournaments t
                LEFT JOIN final_project.venue_availability a USING (tournament_id)
                LEFT JOIN final_project.venues v ON v.venue_id = a.venue_id
                WHERE t.tournament_id = @tournament_id
                ORDER BY v.venue_name, a.venue_id, a.available_from
                """;
            await using var conn = new NpgsqlConnection(conn_string);
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("tournament_id", tournament_id);
            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            var response = new Get_venues_response { tournament_id = tournament_id };
            var venues = new Dictionary<int, Tournament_venue>();
            do
            {
                if (reader.IsDBNull(0))
                    continue;

                var venue_id = reader.GetInt32(0);
                if (!venues.TryGetValue(venue_id, out var venue))
                {
                    venue = new Tournament_venue(venue_id, reader.GetString(1));
                    venues.Add(venue_id, venue);
                    response.venues.Add(venue);
                }

                venue.availability.Add(new Venue_availability(reader.GetDateTime(2), reader.GetDateTime(3)));
            }
            while (await reader.ReadAsync());

            return response;
        }

        public async Task<Edit_team_response> EditTeam(int team_id, Edit_team_request edit_Team_Request)
        {
            var conn = new NpgsqlConnection(conn_string);

            try
            {
                await conn.OpenAsync();

                var get_team_cmd = new NpgsqlCommand($"SELECT * FROM vw_teams WHERE team_id = {team_id}", conn);

                var team_reader = await get_team_cmd.ExecuteReaderAsync();

                while (await team_reader.ReadAsync())
                {
                    var team_name = team_reader.GetString(2);
                    var coach_id = team_reader.GetInt32(3);
                    var coach_name = team_reader.GetString(4);
                    var coach_email = team_reader.GetString(5);
                    var age_group_id = team_reader.GetInt32(6);
                    var age_group = team_reader.GetString(7);

                    if (edit_Team_Request.team_name != "")
                    {
                        team_name = edit_Team_Request.team_name;
                    }

                    if (edit_Team_Request.coach_id != 0)
                    {
                        coach_id = edit_Team_Request.coach_id;
                    }

                    if (edit_Team_Request.age_group_id != 0)
                    {
                        age_group_id = edit_Team_Request.age_group_id;
                    }

                    var update_team_cmd = new NpgsqlCommand($"UPDATE SET team_name={team_name}, coach_id={coach_id}, age_group_id={age_group_id} vw_teams WHERE team_id = {team_id}", conn);

                    var team_without_division_info = new Team_without_division_info(team_id, team_name, coach_id, coach_name, coach_email, age_group_id, age_group);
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

                var delete_team_cmd = new NpgsqlCommand($"DELETE FROM vw_teams WHERE team_id = {team_id}", conn);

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

                var delete_from_teams_table_cmd = new NpgsqlCommand($"DELETE FROM vw_teams WHERE tournament_id = {tournament_id}", conn);
                var delete_from_venues_table_cmd = new NpgsqlCommand($"DELETE FROM vw_venues WHERE tournament_id = {tournament_id}", conn);
                var delete_from_tournament_info_table_cmd = new NpgsqlCommand($"DELETE FROM vw_tournament_info WHERE tournament_id = {tournament_id}", conn);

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

            try
            {
                await conn.OpenAsync();

                foreach (var game in schedule)
                {
                    var insert_team_cmd = new NpgsqlCommand($"INSERT INTO matches VALUES " +
                            $"({tournament_id}, " +
                            $"({game.home_team_id}, " +
                            $"{game.away_team_id}, " +
                            $"{game.venue_id}, " +
                            $"{game.start_time}, " +
                            $"{game.end_time})", conn);

                    insert_team_cmd.ExecuteReader();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error storing the schedule in the database: {ex.Message}");
            }
        }

        public Task updateTeam(Team team)
        {
            throw new NotImplementedException();
        }

        public Task createTeam()
        {
            throw new NotImplementedException();
        }
    }
}
