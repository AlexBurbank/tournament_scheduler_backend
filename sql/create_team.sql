-- Install in psql:
--   \i /Users/keitabacon/Desktop/tournament_scheduler_backend/sql/create_team.sql
--
-- Inputs: team name, existing coach ID, existing age group ID,
-- and existing division ID (NULL for an unassigned team).
-- The last NULL in CALL is the placeholder for the returned team ID.
--
-- Find valid IDs:
--   SELECT coach_id, coach_name FROM final_project.coaches ORDER BY coach_id;
--   SELECT age_group_id, age_group FROM final_project.agegroups ORDER BY age_group_id;
--   SELECT division_id, division_name FROM final_project.divisions ORDER BY division_id;
--
-- Example (substitute IDs from the queries above):
--   CALL final_project.create_team('Thunder United', 1, 1, NULL, NULL);
--
-- Check the team using the new_team_id returned by CALL:
--   SELECT * FROM final_project.teams WHERE team_id = <new_team_id>;
--
-- Register the team separately in final_project.tournament_teams to make it
-- appear in the tournament's vw_teams results.

CREATE OR REPLACE PROCEDURE final_project.create_team(
    IN p_team_name text,
    IN p_coach_id integer,
    IN p_age_group_id integer,
    IN p_division_id integer,
    OUT new_team_id integer
)
LANGUAGE plpgsql
AS $$
BEGIN
    IF p_team_name IS NULL OR btrim(p_team_name) = '' THEN
        RAISE EXCEPTION 'Team name is required'
            USING ERRCODE = '22023';
    END IF;

    INSERT INTO final_project.teams (team_name, coach_id, age_group_id, division_id)
    VALUES (btrim(p_team_name), p_coach_id, p_age_group_id, p_division_id)
    RETURNING team_id INTO new_team_id;
END;
$$;

COMMENT ON PROCEDURE final_project.create_team(text, integer, integer, integer) IS
    'Creates a team using an existing coach and age group, allows a NULL division, and returns the generated team ID. Tournament registration is separate.';
