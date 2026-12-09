BEGIN;

-- Division assignments belong to registrations. Existing team-level assignments
-- are left on teams because their intended tournament cannot be inferred.
ALTER TABLE final_project.tournament_teams
    ADD COLUMN IF NOT EXISTS division_id integer
    REFERENCES final_project.divisions (division_id);

CREATE OR REPLACE VIEW final_project.vw_teams AS
SELECT tt.tournament_id, t.team_id, t.team_name,
       c.coach_id, c.coach_name, c.coach_email,
       a.age_group_id, a.age_group, d.division_id, d.division_name
FROM final_project.teams t
LEFT JOIN final_project.tournament_teams tt USING (team_id)
JOIN final_project.coaches c ON c.coach_id = t.coach_id
JOIN final_project.agegroups a ON a.age_group_id = t.age_group_id
LEFT JOIN final_project.divisions d ON d.division_id = COALESCE(tt.division_id, t.division_id);

CREATE OR REPLACE VIEW final_project.vw_tournament_info AS
SELECT t.tournament_id, t.tournament_name, t.start_date, t.end_date,
       p.point_name, p.point_value
FROM final_project.tournaments t
LEFT JOIN final_project.tournament_points tp USING (tournament_id)
LEFT JOIN final_project.points p USING (point_id);

CREATE OR REPLACE VIEW final_project.vw_venues AS
SELECT v.venue_name, a.available_from, a.available_until,
       a.tournament_id, a.venue_id, a.availability_id
FROM final_project.venue_availability a
JOIN final_project.venues v USING (venue_id);

CREATE OR REPLACE VIEW final_project.vw_matches AS
SELECT m.tournament_id, m.match_id, m.home_team_id,
       home.team_name AS home_team_name,
       m.away_team_id, away.team_name AS away_team_name,
       m.venue_id, v.venue_name, m.start_time, m.end_time
FROM final_project.matches m
JOIN final_project.teams home ON home.team_id = m.home_team_id
JOIN final_project.teams away ON away.team_id = m.away_team_id
JOIN final_project.venues v USING (venue_id);

CREATE OR REPLACE PROCEDURE final_project.remove_team_registration(
    p_tournament_id integer, p_team_id integer
)
LANGUAGE plpgsql AS $$
BEGIN
    PERFORM 1 FROM final_project.tournaments
    WHERE tournament_id = p_tournament_id FOR UPDATE;

    IF NOT EXISTS (
        SELECT 1 FROM final_project.tournament_teams
        WHERE tournament_id = p_tournament_id AND team_id = p_team_id
    ) THEN
        RAISE EXCEPTION USING ERRCODE = 'P0002', MESSAGE = 'REGISTRATION_NOT_FOUND';
    END IF;

    IF EXISTS (
        SELECT 1 FROM final_project.matches
        WHERE tournament_id = p_tournament_id
          AND p_team_id IN (home_team_id, away_team_id)
    ) THEN
        RAISE EXCEPTION USING ERRCODE = 'P0001', MESSAGE = 'REGISTRATION_HAS_MATCHES';
    END IF;

    DELETE FROM final_project.tournament_teams
    WHERE tournament_id = p_tournament_id AND team_id = p_team_id;
END;
$$;

CREATE OR REPLACE PROCEDURE final_project.delete_tournament(p_tournament_id integer)
LANGUAGE plpgsql AS $$
BEGIN
    PERFORM 1 FROM final_project.tournaments
    WHERE tournament_id = p_tournament_id FOR UPDATE;
    IF NOT FOUND THEN
        RAISE EXCEPTION USING ERRCODE = 'P0002', MESSAGE = 'TOURNAMENT_NOT_FOUND';
    END IF;

    DELETE FROM final_project.matches WHERE tournament_id = p_tournament_id;
    DELETE FROM final_project.tournament_teams WHERE tournament_id = p_tournament_id;
    DELETE FROM final_project.venue_availability WHERE tournament_id = p_tournament_id;
    DELETE FROM final_project.tournament_points WHERE tournament_id = p_tournament_id;
    DELETE FROM final_project.tournaments WHERE tournament_id = p_tournament_id;
END;
$$;

-- A function lets PATCH return the updated projection in one statement.
CREATE OR REPLACE FUNCTION final_project.update_team(p_team_id integer, p_patch jsonb)
RETURNS TABLE (
    team_id integer, team_name text, coach_id integer, coach_name text,
    coach_email text, age_group_id integer, age_group text
)
LANGUAGE plpgsql AS $$
DECLARE
    current_age_group integer;
    new_age_group integer;
    new_coach integer;
    new_division integer;
BEGIN
    IF jsonb_typeof(p_patch) IS DISTINCT FROM 'object' THEN
        RAISE EXCEPTION USING ERRCODE = '22023', MESSAGE = 'INVALID_REQUEST';
    END IF;
    IF p_patch = '{}'::jsonb
       OR p_patch - ARRAY['team_name', 'coach_id', 'age_group_id', 'division_id'] <> '{}'::jsonb
       OR (p_patch ? 'team_name' AND (
           jsonb_typeof(p_patch->'team_name') <> 'string'
           OR p_patch->>'team_name' !~ '[^[:space:]]'
       )) THEN
        RAISE EXCEPTION USING ERRCODE = '22023', MESSAGE = 'INVALID_REQUEST';
    END IF;

    SELECT t.age_group_id INTO current_age_group
    FROM final_project.teams t WHERE t.team_id = p_team_id FOR UPDATE;
    IF NOT FOUND THEN
        RAISE EXCEPTION USING ERRCODE = 'P0002', MESSAGE = 'TEAM_NOT_FOUND';
    END IF;

    IF p_patch ? 'coach_id' THEN
        IF jsonb_typeof(p_patch->'coach_id') <> 'number'
           OR p_patch->>'coach_id' !~ '^[1-9][0-9]{0,9}$' THEN
            RAISE EXCEPTION USING ERRCODE = '22023', MESSAGE = 'INVALID_COACH';
        END IF;
        SELECT c.coach_id INTO new_coach FROM final_project.coaches c
        WHERE c.coach_id = (p_patch->>'coach_id')::bigint FOR KEY SHARE;
        IF NOT FOUND THEN
            RAISE EXCEPTION USING ERRCODE = '22023', MESSAGE = 'INVALID_COACH';
        END IF;
    END IF;

    IF p_patch ? 'age_group_id' THEN
        IF jsonb_typeof(p_patch->'age_group_id') <> 'number'
           OR p_patch->>'age_group_id' !~ '^[1-9][0-9]{0,9}$' THEN
            RAISE EXCEPTION USING ERRCODE = '22023', MESSAGE = 'INVALID_AGE_GROUP';
        END IF;
        SELECT a.age_group_id INTO new_age_group FROM final_project.agegroups a
        WHERE a.age_group_id = (p_patch->>'age_group_id')::bigint FOR KEY SHARE;
        IF NOT FOUND THEN
            RAISE EXCEPTION USING ERRCODE = '22023', MESSAGE = 'INVALID_AGE_GROUP';
        END IF;
        IF new_age_group IS DISTINCT FROM current_age_group AND (
            EXISTS (SELECT 1 FROM final_project.tournament_teams tt
                    WHERE tt.team_id = p_team_id AND to_jsonb(tt)->>'division_id' IS NOT NULL)
            OR EXISTS (SELECT 1 FROM final_project.matches m
                       WHERE p_team_id IN (m.home_team_id, m.away_team_id))
        ) THEN
            RAISE EXCEPTION USING ERRCODE = 'P0001',
                MESSAGE = 'AGE_GROUP_CHANGE_REQUIRES_RESCHEDULING';
        END IF;
    END IF;

    IF p_patch ? 'division_id' AND p_patch->'division_id' <> 'null'::jsonb THEN
        IF jsonb_typeof(p_patch->'division_id') <> 'number'
           OR p_patch->>'division_id' !~ '^[1-9][0-9]{0,9}$' THEN
            RAISE EXCEPTION USING ERRCODE = '22023', MESSAGE = 'INVALID_DIVISION';
        END IF;
        SELECT d.division_id INTO new_division FROM final_project.divisions d
        WHERE d.division_id = (p_patch->>'division_id')::bigint FOR KEY SHARE;
        IF NOT FOUND THEN
            RAISE EXCEPTION USING ERRCODE = '22023', MESSAGE = 'INVALID_DIVISION';
        END IF;
    END IF;

    UPDATE final_project.teams t
    SET team_name = COALESCE(p_patch->>'team_name', t.team_name),
        coach_id = COALESCE(new_coach, t.coach_id),
        age_group_id = COALESCE(new_age_group, t.age_group_id),
        division_id = CASE WHEN p_patch ? 'division_id' THEN new_division ELSE t.division_id END
    WHERE t.team_id = p_team_id;

    RETURN QUERY
    SELECT t.team_id, t.team_name::text, c.coach_id, c.coach_name::text,
           c.coach_email::text, a.age_group_id, a.age_group::text
    FROM final_project.teams t
    JOIN final_project.coaches c ON c.coach_id = t.coach_id
    JOIN final_project.agegroups a ON a.age_group_id = t.age_group_id
    WHERE t.team_id = p_team_id;
END;
$$;

-- The caller proposes slots. Validate the full round robin and save it atomically.
-- p_slots is an array of objects with home_team_id, away_team_id, venue_id,
-- start_time, and end_time. p_timezone is the tournament's local IANA time zone.
CREATE OR REPLACE PROCEDURE final_project.save_tournament_schedule(
    p_tournament_id integer, p_team_ids integer[], p_venue_ids integer[],
    p_format text, p_duration_minutes integer, p_buffer_minutes integer,
    p_rest_minutes integer, p_timezone text, p_slots jsonb
)
LANGUAGE plpgsql AS $$
DECLARE
    first_day date;
    last_day date;
    duration interval;
    venue_buffer interval;
    team_rest interval;
    expected_pairs bigint;
    locked_teams bigint;
    division_group record;
    new_division_id integer;
BEGIN
    IF p_format IS DISTINCT FROM 'round_robin'
       OR p_duration_minutes IS NULL OR p_duration_minutes <= 0
       OR p_buffer_minutes IS NULL OR p_buffer_minutes < 0
       OR p_rest_minutes IS NULL OR p_rest_minutes < 0
       OR jsonb_typeof(p_slots) IS DISTINCT FROM 'array'
       OR NOT EXISTS (SELECT 1 FROM pg_timezone_names WHERE name = p_timezone) THEN
        RAISE EXCEPTION USING ERRCODE = '22023', MESSAGE = 'INVALID_REQUEST';
    END IF;

    SELECT start_date, end_date INTO first_day, last_day
    FROM final_project.tournaments
    WHERE tournament_id = p_tournament_id FOR UPDATE;
    IF NOT FOUND THEN
        RAISE EXCEPTION USING ERRCODE = 'P0002', MESSAGE = 'TOURNAMENT_NOT_FOUND';
    END IF;
    IF EXISTS (SELECT 1 FROM final_project.matches WHERE tournament_id = p_tournament_id) THEN
        RAISE EXCEPTION USING ERRCODE = 'P0001', MESSAGE = 'SCHEDULE_ALREADY_EXISTS';
    END IF;

    IF COALESCE(cardinality(p_venue_ids), 0) = 0 OR EXISTS (
        SELECT 1 FROM unnest(p_venue_ids) AS selected(id)
        WHERE NOT EXISTS (
            SELECT 1 FROM final_project.venue_availability a
            WHERE a.tournament_id = p_tournament_id AND a.venue_id = selected.id
        )
    ) THEN
        RAISE EXCEPTION USING ERRCODE = '22023', MESSAGE = 'INVALID_VENUE_SELECTION';
    END IF;

    -- Coordinate with PATCH, which locks the team row before changing its age group.
    PERFORM 1 FROM final_project.teams
    WHERE team_id = ANY(p_team_ids) ORDER BY team_id FOR UPDATE;
    GET DIAGNOSTICS locked_teams = ROW_COUNT;
    IF locked_teams < 2 OR locked_teams <> cardinality(p_team_ids) THEN
        RAISE EXCEPTION USING ERRCODE = '22023', MESSAGE = 'INVALID_TEAM_SELECTION';
    END IF;

    IF EXISTS (
        SELECT 1 FROM final_project.teams WHERE team_id = ANY(p_team_ids)
        GROUP BY age_group_id HAVING age_group_id IS NULL OR count(*) < 2
    ) THEN
        RAISE EXCEPTION USING ERRCODE = '22023', MESSAGE = 'INVALID_TEAM_SELECTION';
    END IF;

    SELECT count(*) INTO expected_pairs
    FROM final_project.teams home
    JOIN final_project.teams away ON away.age_group_id = home.age_group_id
                                AND away.team_id > home.team_id
    WHERE home.team_id = ANY(p_team_ids) AND away.team_id = ANY(p_team_ids);

    duration := make_interval(mins => p_duration_minutes);
    venue_buffer := make_interval(mins => p_buffer_minutes);
    team_rest := make_interval(mins => p_rest_minutes);

    IF jsonb_array_length(p_slots) <> expected_pairs OR EXISTS (
        WITH slots AS (
            SELECT * FROM jsonb_to_recordset(p_slots) AS s(
                home_team_id integer, away_team_id integer, venue_id integer,
                start_time timestamptz, end_time timestamptz
            )
        )
        SELECT 1 FROM slots s
        LEFT JOIN final_project.teams h ON h.team_id = s.home_team_id
        LEFT JOIN final_project.teams a ON a.team_id = s.away_team_id
        WHERE (s.home_team_id = ANY(p_team_ids)) IS DISTINCT FROM true
           OR (s.away_team_id = ANY(p_team_ids)) IS DISTINCT FROM true
           OR s.home_team_id = s.away_team_id
           OR h.age_group_id IS DISTINCT FROM a.age_group_id
           OR (s.venue_id = ANY(p_venue_ids)) IS DISTINCT FROM true
           OR (s.end_time - s.start_time) IS DISTINCT FROM duration
           OR s.start_time < (first_day::timestamp AT TIME ZONE p_timezone)
           OR s.end_time > ((last_day + 1)::timestamp AT TIME ZONE p_timezone)
           OR NOT EXISTS (
               SELECT 1 FROM final_project.venue_availability v
               WHERE v.tournament_id = p_tournament_id AND v.venue_id = s.venue_id
                 AND v.available_from <= s.start_time AND v.available_until >= s.end_time
           )
        UNION ALL
        SELECT 1 FROM slots
        GROUP BY least(home_team_id, away_team_id), greatest(home_team_id, away_team_id)
        HAVING count(*) > 1
        UNION ALL
        SELECT 1 FROM slots s
        JOIN slots other
          ON (s.home_team_id, s.away_team_id) < (other.home_team_id, other.away_team_id)
        WHERE (
            s.venue_id = other.venue_id
            AND s.start_time < other.end_time + venue_buffer
            AND other.start_time < s.end_time + venue_buffer
        ) OR (
            ARRAY[s.home_team_id, s.away_team_id] && ARRAY[other.home_team_id, other.away_team_id]
            AND s.start_time < other.end_time + team_rest
            AND other.start_time < s.end_time + team_rest
        )
    ) THEN
        RAISE EXCEPTION USING ERRCODE = 'P0001', MESSAGE = 'INSUFFICIENT_AVAILABILITY';
    END IF;

    -- Registrations and matches commit together after schedule validation.
    INSERT INTO final_project.tournament_teams (tournament_id, team_id)
    SELECT p_tournament_id, id FROM unnest(p_team_ids) AS selected(id)
    ON CONFLICT (tournament_id, team_id) DO NOTHING;

    FOR division_group IN
        SELECT t.age_group_id, a.age_group
        FROM final_project.teams t JOIN final_project.agegroups a USING (age_group_id)
        WHERE t.team_id = ANY(p_team_ids)
        GROUP BY t.age_group_id, a.age_group
        ORDER BY t.age_group_id
    LOOP
        INSERT INTO final_project.divisions (division_name)
        VALUES (division_group.age_group)
        RETURNING division_id INTO new_division_id;

        UPDATE final_project.tournament_teams tt
        SET division_id = new_division_id
        FROM final_project.teams t
        WHERE t.team_id = tt.team_id AND tt.tournament_id = p_tournament_id
          AND t.team_id = ANY(p_team_ids) AND t.age_group_id = division_group.age_group_id;
    END LOOP;

    INSERT INTO final_project.matches (
        tournament_id, home_team_id, away_team_id, venue_id, start_time, end_time
    )
    SELECT p_tournament_id, s.home_team_id, s.away_team_id, s.venue_id, s.start_time, s.end_time
    FROM jsonb_to_recordset(p_slots) AS s(
        home_team_id integer, away_team_id integer, venue_id integer,
        start_time timestamptz, end_time timestamptz
    )
    ORDER BY s.start_time, s.venue_id, s.home_team_id, s.away_team_id;
END;
$$;

-- Returns SQL NULL for a missing tournament. Aggregate each collection
-- independently so joins cannot multiply teams, venues, or matches.
CREATE OR REPLACE FUNCTION final_project.get_tournament(p_tournament_id integer)
RETURNS jsonb
LANGUAGE sql STABLE AS $$
    SELECT jsonb_build_object(
        'tournament_id', t.tournament_id,
        'tournament_name', t.tournament_name,
        'start_date', t.start_date,
        'end_date', t.end_date,
        'scoring_rules', COALESCE((
            SELECT jsonb_agg(jsonb_build_object(
                'point_name', i.point_name, 'point_value', i.point_value
            ) ORDER BY i.point_value DESC, i.point_name)
            FROM final_project.vw_tournament_info i
            WHERE i.tournament_id = t.tournament_id AND i.point_name IS NOT NULL
        ), '[]'::jsonb),
        'teams', COALESCE((
            SELECT jsonb_agg(to_jsonb(team) - 'tournament_id' ORDER BY team.team_name, team.team_id)
            FROM final_project.vw_teams team WHERE team.tournament_id = t.tournament_id
        ), '[]'::jsonb),
        'venues', COALESCE((
            SELECT jsonb_agg(to_jsonb(venue) ORDER BY venue.venue_name, venue.venue_id)
            FROM (
                SELECT v.venue_id, v.venue_name,
                       jsonb_agg(jsonb_build_object(
                           'availability_id', v.availability_id,
                           'available_from', v.available_from,
                           'available_until', v.available_until
                       ) ORDER BY v.available_from, v.availability_id) AS availability
                FROM final_project.vw_venues v
                WHERE v.tournament_id = t.tournament_id
                GROUP BY v.venue_id, v.venue_name
            ) venue
        ), '[]'::jsonb),
        'matches', COALESCE((
            SELECT jsonb_agg(to_jsonb(m) - 'tournament_id' ORDER BY m.start_time, m.match_id)
            FROM final_project.vw_matches m WHERE m.tournament_id = t.tournament_id
        ), '[]'::jsonb)
    )
    FROM final_project.tournaments t WHERE t.tournament_id = p_tournament_id;
$$;

COMMIT;
