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

        public async Task<Get_tournament_teams_response?> getRegisteredTeams(int tournament_id, bool includeAllTeams = true)
        {
            const string sql = """
                SELECT v.team_id, v.team_name, v.coach_id, v.coach_name, v.coach_email,
                       v.age_group_id, v.age_group, v.division_id, v.division_name
                FROM final_project.tournaments t
                LEFT JOIN LATERAL (
                    SELECT DISTINCT ON (team_id) team_id, team_name, coach_id, coach_name,
                           coach_email, age_group_id, age_group, division_id, division_name
                    FROM final_project.vw_teams
                    WHERE @include_all_teams OR tournament_id = t.tournament_id
                    ORDER BY team_id, (tournament_id = t.tournament_id) DESC NULLS LAST, tournament_id
                ) v ON true
                WHERE t.tournament_id = @tournament_id
                ORDER BY v.team_name, v.team_id
                """;
            await using var conn = new NpgsqlConnection(conn_string);
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("tournament_id", tournament_id);
            cmd.Parameters.AddWithValue("include_all_teams", includeAllTeams);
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

        public async Task<Edit_team_response> EditTeam(int team_id, Edit_team_request request)
        {
            var patch = new Dictionary<string, object>();
            if (!string.IsNullOrWhiteSpace(request.team_name))
                patch["team_name"] = request.team_name.Trim();
            if (request.coach_id != 0)
                patch["coach_id"] = request.coach_id;
            if (request.age_group_id != 0)
                patch["age_group_id"] = request.age_group_id;

            await using var conn = new NpgsqlConnection(conn_string);
            await conn.OpenAsync();

            const string sql = "SELECT * FROM final_project.update_team(@team_id, @patch)";
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("team_id", team_id);
            cmd.Parameters.AddWithValue("patch", NpgsqlTypes.NpgsqlDbType.Jsonb,
                System.Text.Json.JsonSerializer.Serialize(patch));

            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                throw new KeyNotFoundException($"Team {team_id} was not found.");

            var team = new Team_without_division_info(reader.GetInt32(0), reader.GetString(1),
                reader.GetInt32(2), reader.GetString(3), reader.GetString(4),
                reader.GetInt32(5), reader.GetString(6));
            return new Edit_team_response("Team updated.", team);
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

        public async Task putSchedule(int tournament_id, Create_tournament_request request, List<Game> schedule)
        {
            const string sql = """
                CALL final_project.save_tournament_schedule(@tournament_id, @team_ids, @venue_ids,
                    @format, @duration, @buffer, @rest, @timezone, @slots)
                """;
            var settings = request.Schedule_settings;
            var slots = schedule.Select(game => new
            {
                game.home_team_id,
                game.away_team_id,
                game.venue_id,
                game.start_time,
                game.end_time
            });

            await using var conn = new NpgsqlConnection(conn_string);
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("tournament_id", tournament_id);
            cmd.Parameters.AddWithValue("team_ids", request.Team_ids);
            cmd.Parameters.AddWithValue("venue_ids", request.Venue_ids);
            cmd.Parameters.AddWithValue("format", settings.format);
            cmd.Parameters.AddWithValue("duration", settings.match_duration_minutes);
            cmd.Parameters.AddWithValue("buffer", settings.buffer_minutes);
            cmd.Parameters.AddWithValue("rest", settings.minimum_rest_minutes);
            cmd.Parameters.AddWithValue("timezone", settings.timezone);
            cmd.Parameters.AddWithValue("slots", NpgsqlTypes.NpgsqlDbType.Jsonb, System.Text.Json.JsonSerializer.Serialize(slots));
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task createTeam(Create_team_request request)
        {
            const string sql = "CALL final_project.create_team(@name, @coach_id, @age_group_id, @division_id, NULL)";
            await using var conn = new NpgsqlConnection(conn_string);
            await conn.OpenAsync();

            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("name", request._name);
            cmd.Parameters.AddWithValue("coach_id", request._coach_id);
            cmd.Parameters.AddWithValue("age_group_id", request._age_group_id);
            cmd.Parameters.AddWithValue("division_id", NpgsqlTypes.NpgsqlDbType.Integer,
                (object?)request._division_id ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task updateTeam(int team_id, int division_id, string division_name)
        {
            var conn = new NpgsqlConnection(conn_string);

            try
            {
                await conn.OpenAsync();

                var update_team_cmd = new NpgsqlCommand($"UPDATE SET division_id={division_id}, division_name=\"{division_name}\" vw_teams WHERE team_id = {team_id}", conn);
                await update_team_cmd.ExecuteReaderAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error opening database connection: {ex.Message}");
            }
        }
    }
}
