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

            // The view returns one row per scoring rule, plus an empty rule row for a tournament with none.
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

        // The roster and scheduler can include all teams, even before registration.
        public async Task<Get_tournament_teams_response?> getRegisteredTeams(int tournament_id, bool includeAllTeams = true)
        {
            const string sql = """
                SELECT v.team_id, v.team_name, v.coach_id, v.coach_name, v.coach_email,
                       v.age_group_id, v.age_group, v.division_id, v.division_name
                FROM final_project.tournaments t
                -- Pick one row per team and prefer its registration for the requested tournament.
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
            // The query returns one row per availability window. Group windows by venue ID.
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

        public async Task<List<Tournament_summary>> GetTournaments()
        {
            const string sql = """
                SELECT tournament_id, tournament_name
                FROM final_project.tournaments
                ORDER BY tournament_id
                """;
            await using var conn = new NpgsqlConnection(conn_string);
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            var tournaments = new List<Tournament_summary>();
            while (await reader.ReadAsync())
                tournaments.Add(new Tournament_summary(reader.GetInt32(0), reader.GetString(1)));

            return tournaments;
        }

        public async Task<List<Game>?> GetTournamentMatches(int tournament_id)
        {
            const string sql = """
                SELECT m.match_id, m.home_team_id, m.home_team_name, m.away_team_id,
                       m.away_team_name, m.venue_id, m.venue_name, m.start_time, m.end_time
                FROM final_project.tournaments t
                LEFT JOIN final_project.vw_matches m USING (tournament_id)
                WHERE t.tournament_id = @tournament_id
                ORDER BY m.start_time, m.match_id
                """;
            await using var conn = new NpgsqlConnection(conn_string);
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("tournament_id", tournament_id);
            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            // A left join gives a known tournament with no games an empty list while an unknown ID returns null.
            var matches = new List<Game>();
            do
            {
                if (reader.IsDBNull(0))
                    continue;

                matches.Add(new Game
                {
                    match_id = reader.GetInt32(0),
                    home_team_id = reader.GetInt32(1),
                    home_team_name = reader.GetString(2),
                    away_team_id = reader.GetInt32(3),
                    away_team_name = reader.GetString(4),
                    venue_id = reader.GetInt32(5),
                    venue_name = reader.GetString(6),
                    start_time = reader.GetDateTime(7),
                    end_time = reader.GetDateTime(8)
                });
            }
            while (await reader.ReadAsync());

            return matches;
        }

        public async Task<Edit_team_response> EditTeam(int team_id, Edit_team_request request)
        {
            // Omit unset request values so a partial edit leaves those team fields alone.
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

        public async Task<bool> DeleteTeam(int team_id)
        {
            await using var conn = new NpgsqlConnection(conn_string);
            await conn.OpenAsync();
            await using var transaction = await conn.BeginTransactionAsync();
            await using var cmd = new NpgsqlCommand(
                "SELECT team_id FROM final_project.teams WHERE team_id = @team_id FOR UPDATE", conn, transaction);
            cmd.Parameters.AddWithValue("team_id", team_id);

            if (await cmd.ExecuteScalarAsync() is null)
                return false;

            cmd.CommandText = """
                SELECT EXISTS (
                    SELECT 1 FROM final_project.matches
                    WHERE home_team_id = @team_id OR away_team_id = @team_id
                )
                """;
            if (await cmd.ExecuteScalarAsync() is true)
                throw new InvalidOperationException("This team has saved matches and cannot be deleted.");

            // Delete registrations and the team together so a failed deletion leaves registrations intact.
            cmd.CommandText = "DELETE FROM final_project.tournament_teams WHERE team_id = @team_id";
            await cmd.ExecuteNonQueryAsync();

            cmd.CommandText = "DELETE FROM final_project.teams WHERE team_id = @team_id";
            var deleted = await cmd.ExecuteNonQueryAsync();
            await transaction.CommitAsync();
            return deleted == 1;
        }

        public async Task DeleteTournament(int tournament_id)
        {
            await using var conn = new NpgsqlConnection(conn_string);
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(
                "CALL final_project.delete_tournament(@tournament_id)", conn);
            cmd.Parameters.AddWithValue("tournament_id", tournament_id);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> putSchedule(int tournament_id, Create_tournament_request request, List<Game> schedule)
        {
            const string sql = """
                CALL final_project.save_tournament_schedule(@tournament_id, @team_ids, @venue_ids,
                    @format, @duration, @buffer, @rest, @timezone, @slots)
                """;
            var settings = request.Schedule_settings;
            // Send the fields the procedure validates before it saves divisions and matches together.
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
            await using var transaction = await conn.BeginTransactionAsync();

            // Copy the template and save its new schedule in one transaction.
            var savedTournamentId = tournament_id;
            if (!string.IsNullOrWhiteSpace(request.Tournament_name))
            {
                savedTournamentId = await CreateTournamentFromTemplate(
                    conn, transaction, tournament_id, request.Tournament_name.Trim(), request.Venue_ids);
            }

            await using var cmd = new NpgsqlCommand(sql, conn, transaction);
            cmd.Parameters.AddWithValue("tournament_id", savedTournamentId);
            cmd.Parameters.AddWithValue("team_ids", request.Team_ids);
            cmd.Parameters.AddWithValue("venue_ids", request.Venue_ids);
            cmd.Parameters.AddWithValue("format", settings.format);
            cmd.Parameters.AddWithValue("duration", settings.match_duration_minutes);
            cmd.Parameters.AddWithValue("buffer", settings.buffer_minutes);
            cmd.Parameters.AddWithValue("rest", settings.minimum_rest_minutes);
            cmd.Parameters.AddWithValue("timezone", settings.timezone);
            cmd.Parameters.AddWithValue("slots", NpgsqlTypes.NpgsqlDbType.Jsonb, System.Text.Json.JsonSerializer.Serialize(slots));
            await cmd.ExecuteNonQueryAsync();
            await transaction.CommitAsync();
            return savedTournamentId;
        }

        private static async Task<int> CreateTournamentFromTemplate(
            NpgsqlConnection conn, NpgsqlTransaction transaction, int templateId, string name, int[] venueIds)
        {
            const string createSql = """
                INSERT INTO final_project.tournaments (tournament_name, start_date, end_date)
                SELECT @name, start_date, end_date
                FROM final_project.tournaments
                WHERE tournament_id = @template_id
                RETURNING tournament_id
                """;
            await using var cmd = new NpgsqlCommand(createSql, conn, transaction);
            cmd.Parameters.AddWithValue("name", name);
            cmd.Parameters.AddWithValue("template_id", templateId);
            if (await cmd.ExecuteScalarAsync() is not int newId)
                throw new KeyNotFoundException("Tournament template not found.");

            // Copy availability only for venues chosen in the dialog.
            cmd.CommandText = """
                INSERT INTO final_project.venue_availability (tournament_id, venue_id, available_from, available_until)
                SELECT @new_id, venue_id, available_from, available_until
                FROM final_project.venue_availability
                WHERE tournament_id = @template_id AND venue_id = ANY(@venue_ids)
                """;
            cmd.Parameters.AddWithValue("new_id", newId);
            cmd.Parameters.AddWithValue("venue_ids", venueIds);
            await cmd.ExecuteNonQueryAsync();

            cmd.CommandText = """
                INSERT INTO final_project.tournament_points (tournament_id, point_id)
                SELECT @new_id, point_id
                FROM final_project.tournament_points
                WHERE tournament_id = @template_id
                """;
            await cmd.ExecuteNonQueryAsync();

            return newId;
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
