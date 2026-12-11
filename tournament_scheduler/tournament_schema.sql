--
-- PostgreSQL database dump
--

\restrict isCSiDRCDLau9KmP2dwaKkqqQsrTrOfVXVqJ5rA0RdfZZMgAcKToDfKrZPbmBHA

-- Dumped from database version 17.11 (Postgres.app)
-- Dumped by pg_dump version 17.11 (Postgres.app)

-- tables, views, and stored proceedures needed for postgres database setup

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Name: tournament; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA tournament;


--
-- Name: create_tournament(text, date, date, jsonb); Type: PROCEDURE; Schema: tournament; Owner: -
--

CREATE PROCEDURE tournament.create_tournament(IN p_tournament_name text, IN p_start_date date, IN p_end_date date, IN p_matches jsonb, OUT new_tournament_id integer)
    LANGUAGE plpgsql
    AS $$
BEGIN
    IF p_tournament_name IS NULL OR btrim(p_tournament_name) = '' THEN
        RAISE EXCEPTION 'Tournament name is required';
    END IF;

    IF p_start_date IS NULL OR p_end_date IS NULL
       OR p_end_date < p_start_date THEN
        RAISE EXCEPTION 'Provide a valid tournament date range';
    END IF;

    IF jsonb_typeof(p_matches) IS DISTINCT FROM 'array' THEN
        RAISE EXCEPTION 'Matches must be an array';
    END IF;

    IF jsonb_array_length(p_matches) = 0 THEN
        RAISE EXCEPTION 'Provide at least one match';
    END IF;

    INSERT INTO tournament.tournaments (tournament_name, start_date, end_date)
    VALUES (p_tournament_name, p_start_date, p_end_date)
    RETURNING tournament_id INTO new_tournament_id;

    INSERT INTO tournament.matches (
        tournament_id, home_team_id, away_team_id, venue_id, start_time, end_time
    )
    SELECT new_tournament_id, m.home_team_id, m.away_team_id,
           m.venue_id, m.start_time, m.end_time
    FROM jsonb_to_recordset(p_matches) AS m(
        home_team_id integer,
        away_team_id integer,
        venue_id integer,
        start_time timestamptz,
        end_time timestamptz
    );

    IF EXISTS (
        SELECT 1
        FROM tournament.matches
        WHERE tournament_id = new_tournament_id
          AND (home_team_id = away_team_id OR end_time <= start_time)
    ) THEN
        RAISE EXCEPTION 'Each match needs two different teams and an end time after its start time';
    END IF;
END;
$$;


--
-- Name: delete_team(integer); Type: PROCEDURE; Schema: tournament; Owner: -
--

CREATE PROCEDURE tournament.delete_team(IN p_team_id integer)
    LANGUAGE sql
    AS $$
    DELETE FROM tournament.tournament_teams
    WHERE team_id = p_team_id;

    DELETE FROM tournament.matches
    WHERE home_team_id = p_team_id OR away_team_id = p_team_id;

    DELETE FROM tournament.teams
    WHERE team_id = p_team_id;
$$;


--
-- Name: delete_tournament(integer); Type: PROCEDURE; Schema: tournament; Owner: -
--

CREATE PROCEDURE tournament.delete_tournament(IN p_tournament_id integer)
    LANGUAGE plpgsql
    AS $$
BEGIN
    -- Lock the tournament while its dependent rows are deleted.
    PERFORM 1
    FROM tournament.tournaments
    WHERE tournament_id = p_tournament_id
    FOR UPDATE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Tournament % does not exist', p_tournament_id;
    END IF;

    DELETE FROM tournament.matches
    WHERE tournament_id = p_tournament_id;

    DELETE FROM tournament.tournament_teams
    WHERE tournament_id = p_tournament_id;

    DELETE FROM tournament.tournament_points
    WHERE tournament_id = p_tournament_id;

    DELETE FROM tournament.venue_availability
    WHERE tournament_id = p_tournament_id;

    DELETE FROM tournament.tournaments
    WHERE tournament_id = p_tournament_id;
END;
$$;


--
-- Name: patch_team(integer, jsonb); Type: PROCEDURE; Schema: tournament; Owner: -
--

CREATE PROCEDURE tournament.patch_team(IN p_team_id integer, IN p_patch jsonb)
    LANGUAGE plpgsql
    AS $$
DECLARE
    v_coach_id integer;
    v_age_group_id integer;
    v_division_id integer;
BEGIN
    IF jsonb_typeof(p_patch) IS DISTINCT FROM 'object' THEN
        RAISE EXCEPTION 'Expected a JSON object';
    END IF;

    IF p_patch - ARRAY[
        'team_name', 'coach_name', 'coach_email', 'age_group', 'division_name'
    ] <> '{}'::jsonb THEN
        RAISE EXCEPTION 'Patch contains an unsupported field';
    END IF;

    SELECT coach_id, age_group_id, division_id
    INTO v_coach_id, v_age_group_id, v_division_id
    FROM tournament.teams
    WHERE team_id = p_team_id
    FOR UPDATE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Team % does not exist', p_team_id;
    END IF;

    IF p_patch ? 'age_group' THEN
        SELECT age_group_id INTO STRICT v_age_group_id
        FROM tournament.agegroups
        WHERE age_group = p_patch ->> 'age_group';
    END IF;

    IF p_patch ? 'division_name' THEN
        IF p_patch ->> 'division_name' IS NULL THEN
            v_division_id := NULL;
        ELSE
            SELECT division_id INTO STRICT v_division_id
            FROM tournament.divisions
            WHERE division_name = p_patch ->> 'division_name';
        END IF;
    END IF;

    IF p_patch ?| ARRAY['team_name', 'age_group', 'division_name'] THEN
        UPDATE tournament.teams
        SET team_name = CASE
                WHEN p_patch ? 'team_name' THEN p_patch ->> 'team_name'
                ELSE team_name
            END,
            age_group_id = v_age_group_id,
            division_id = v_division_id
        WHERE team_id = p_team_id;
    END IF;

    IF p_patch ?| ARRAY['coach_name', 'coach_email'] THEN
        UPDATE tournament.coaches
        SET coach_name = CASE
                WHEN p_patch ? 'coach_name' THEN p_patch ->> 'coach_name'
                ELSE coach_name
            END,
            coach_email = CASE
                WHEN p_patch ? 'coach_email' THEN p_patch ->> 'coach_email'
                ELSE coach_email
            END
        WHERE coach_id = v_coach_id;
    END IF;
END;
$$;

--
-- Name: create_team(text, integer, integer, integer, integer); Type: PROCEDURE; Schema: tournament; Owner: -
--

CREATE OR REPLACE PROCEDURE tournament.create_team(
    IN p_team_name text,
    IN p_coach_id integer,
    IN p_age_group_id integer,
    IN p_division_id integer,
    OUT new_team_id integer
)
AS $$
BEGIN
    IF p_team_name IS NULL OR btrim(p_team_name) = '' THEN
        RAISE EXCEPTION 'Team name is required'
            USING ERRCODE = '22023';
    END IF;

    INSERT INTO final_project.teams (
        team_name, coach_id, age_group_id, division_id
    )
    VALUES (
       p_team_name, p_coach_id, p_age_group_id, p_division_id
    )
    RETURNING team_id INTO new_team_id;
END;
$$;



SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: agegroups; Type: TABLE; Schema: tournament; Owner: -
--

CREATE TABLE tournament.agegroups (
    age_group_id integer NOT NULL,
    age_group character varying NOT NULL
);


--
-- Name: agegroups_age_group_id_seq; Type: SEQUENCE; Schema: tournament; Owner: -
--

ALTER TABLE tournament.agegroups ALTER COLUMN age_group_id ADD GENERATED BY DEFAULT AS IDENTITY (
    SEQUENCE NAME tournament.agegroups_age_group_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: coaches; Type: TABLE; Schema: tournament; Owner: -
--

CREATE TABLE tournament.coaches (
    coach_id integer NOT NULL,
    coach_name character varying NOT NULL,
    coach_email character varying NOT NULL
);


--
-- Name: coaches_coach_id_seq; Type: SEQUENCE; Schema: tournament; Owner: -
--

ALTER TABLE tournament.coaches ALTER COLUMN coach_id ADD GENERATED BY DEFAULT AS IDENTITY (
    SEQUENCE NAME tournament.coaches_coach_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: divisions; Type: TABLE; Schema: tournament; Owner: -
--

CREATE TABLE tournament.divisions (
    division_id integer NOT NULL,
    division_name character varying NOT NULL
);


--
-- Name: divisions_division_id_seq; Type: SEQUENCE; Schema: tournament; Owner: -
--

ALTER TABLE tournament.divisions ALTER COLUMN division_id ADD GENERATED BY DEFAULT AS IDENTITY (
    SEQUENCE NAME tournament.divisions_division_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: matches; Type: TABLE; Schema: tournament; Owner: -
--

CREATE TABLE tournament.matches (
    match_id integer NOT NULL,
    tournament_id integer NOT NULL,
    home_team_id integer NOT NULL,
    away_team_id integer NOT NULL,
    venue_id integer NOT NULL,
    start_time timestamp with time zone NOT NULL,
    end_time timestamp with time zone NOT NULL
);


--
-- Name: matches_match_id_seq; Type: SEQUENCE; Schema: tournament; Owner: -
--

ALTER TABLE tournament.matches ALTER COLUMN match_id ADD GENERATED BY DEFAULT AS IDENTITY (
    SEQUENCE NAME tournament.matches_match_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: points; Type: TABLE; Schema: tournament; Owner: -
--

CREATE TABLE tournament.points (
    point_id integer NOT NULL,
    point_name character varying NOT NULL,
    point_value integer NOT NULL
);


--
-- Name: points_point_id_seq; Type: SEQUENCE; Schema: tournament; Owner: -
--

ALTER TABLE tournament.points ALTER COLUMN point_id ADD GENERATED BY DEFAULT AS IDENTITY (
    SEQUENCE NAME tournament.points_point_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: teams; Type: TABLE; Schema: tournament; Owner: -
--

CREATE TABLE tournament.teams (
    team_id integer NOT NULL,
    team_name character varying NOT NULL,
    coach_id integer NOT NULL,
    division_id integer,
    age_group_id integer NOT NULL
);


--
-- Name: teams_team_id_seq; Type: SEQUENCE; Schema: tournament; Owner: -
--

ALTER TABLE tournament.teams ALTER COLUMN team_id ADD GENERATED BY DEFAULT AS IDENTITY (
    SEQUENCE NAME tournament.teams_team_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: tournament_points; Type: TABLE; Schema: tournament; Owner: -
--

CREATE TABLE tournament.tournament_points (
    tournament_id integer NOT NULL,
    point_id integer NOT NULL
);


--
-- Name: tournament_teams; Type: TABLE; Schema: tournament; Owner: -
--

CREATE TABLE tournament.tournament_teams (
    tournament_id integer NOT NULL,
    team_id integer NOT NULL
);


--
-- Name: tournaments; Type: TABLE; Schema: tournament; Owner: -
--

CREATE TABLE tournament.tournaments (
    tournament_id integer NOT NULL,
    tournament_name character varying NOT NULL,
    start_date date NOT NULL,
    end_date date NOT NULL
);


--
-- Name: tournaments_tournament_id_seq; Type: SEQUENCE; Schema: tournament; Owner: -
--

ALTER TABLE tournament.tournaments ALTER COLUMN tournament_id ADD GENERATED BY DEFAULT AS IDENTITY (
    SEQUENCE NAME tournament.tournaments_tournament_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: venue_availability; Type: TABLE; Schema: tournament; Owner: -
--

CREATE TABLE tournament.venue_availability (
    availability_id integer NOT NULL,
    tournament_id integer NOT NULL,
    venue_id integer NOT NULL,
    available_from timestamp with time zone NOT NULL,
    available_until timestamp with time zone NOT NULL
);


--
-- Name: venue_availability_availability_id_seq; Type: SEQUENCE; Schema: tournament; Owner: -
--

ALTER TABLE tournament.venue_availability ALTER COLUMN availability_id ADD GENERATED BY DEFAULT AS IDENTITY (
    SEQUENCE NAME tournament.venue_availability_availability_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: venues; Type: TABLE; Schema: tournament; Owner: -
--

CREATE TABLE tournament.venues (
    venue_id integer NOT NULL,
    venue_name character varying NOT NULL
);


--
-- Name: venues_venue_id_seq; Type: SEQUENCE; Schema: tournament; Owner: -
--

ALTER TABLE tournament.venues ALTER COLUMN venue_id ADD GENERATED BY DEFAULT AS IDENTITY (
    SEQUENCE NAME tournament.venues_venue_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: vw_matches; Type: VIEW; Schema: tournament; Owner: -
--

CREATE VIEW tournament.vw_matches AS
 SELECT m.match_id,
    m.tournament_id,
    m.home_team_id,
    home.team_name AS home_team_name,
    home.division_id AS home_division_id,
    hd.division_name AS home_division_name,
    home.age_group_id AS home_age_group_id,
    ha.age_group AS home_age_group,
    m.away_team_id,
    away.team_name AS away_team_name,
    away.division_id AS away_division_id,
    ad.division_name AS away_division_name,
    away.age_group_id AS away_age_group_id,
    aa.age_group AS away_age_group,
    m.venue_id,
    v.venue_name,
    m.start_time,
    m.end_time
   FROM (((((((tournament.matches m
     JOIN tournament.teams home ON ((home.team_id = m.home_team_id)))
     JOIN tournament.teams away ON ((away.team_id = m.away_team_id)))
     LEFT JOIN tournament.divisions hd ON ((hd.division_id = home.division_id)))
     LEFT JOIN tournament.divisions ad ON ((ad.division_id = away.division_id)))
     LEFT JOIN tournament.agegroups ha ON ((ha.age_group_id = home.age_group_id)))
     LEFT JOIN tournament.agegroups aa ON ((aa.age_group_id = away.age_group_id)))
     JOIN tournament.venues v ON ((v.venue_id = m.venue_id)));


--
-- Name: vw_teams; Type: VIEW; Schema: tournament; Owner: -
--

CREATE VIEW tournament.vw_teams AS
 SELECT tt.tournament_id,
    t.team_id,
    t.team_name,
    c.coach_id,
    c.coach_name,
    c.coach_email,
    a.age_group_id,
    a.age_group,
    d.division_id,
    d.division_name
   FROM ((((tournament.tournament_teams tt
     JOIN tournament.teams t ON ((tt.team_id = t.team_id)))
     JOIN tournament.coaches c ON ((t.coach_id = c.coach_id)))
     JOIN tournament.agegroups a ON ((t.age_group_id = a.age_group_id)))
     LEFT JOIN tournament.divisions d ON ((t.division_id = d.division_id)));


--
-- Name: vw_tournament_info; Type: VIEW; Schema: tournament; Owner: -
--

CREATE VIEW tournament.vw_tournament_info AS
 SELECT t.tournament_id,
    t.tournament_name,
    t.start_date,
    t.end_date,
    p.point_name,
    p.point_value
   FROM ((tournament.tournaments t
     JOIN tournament.tournament_points tp ON ((t.tournament_id = tp.tournament_id)))
     JOIN tournament.points p ON ((tp.point_id = p.point_id)));


--
-- Name: vw_venues; Type: VIEW; Schema: tournament; Owner: -
--

CREATE VIEW tournament.vw_venues AS
 SELECT v.venue_name,
    a.available_from,
    a.available_until
   FROM (tournament.venue_availability a
     JOIN tournament.venues v ON ((v.venue_id = a.venue_id)))
  WHERE (a.tournament_id = 1)
  ORDER BY v.venue_name, a.available_from;


--
-- Name: agegroups agegroups_pkey; Type: CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.agegroups
    ADD CONSTRAINT agegroups_pkey PRIMARY KEY (age_group_id);


--
-- Name: coaches coaches_pkey; Type: CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.coaches
    ADD CONSTRAINT coaches_pkey PRIMARY KEY (coach_id);


--
-- Name: divisions divisions_pkey; Type: CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.divisions
    ADD CONSTRAINT divisions_pkey PRIMARY KEY (division_id);


--
-- Name: matches matches_pkey; Type: CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.matches
    ADD CONSTRAINT matches_pkey PRIMARY KEY (match_id);


--
-- Name: points points_pkey; Type: CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.points
    ADD CONSTRAINT points_pkey PRIMARY KEY (point_id);


--
-- Name: teams teams_pkey; Type: CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.teams
    ADD CONSTRAINT teams_pkey PRIMARY KEY (team_id);


--
-- Name: tournament_points tournament_points_pkey; Type: CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.tournament_points
    ADD CONSTRAINT tournament_points_pkey PRIMARY KEY (tournament_id, point_id);


--
-- Name: tournament_teams tournament_teams_pkey; Type: CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.tournament_teams
    ADD CONSTRAINT tournament_teams_pkey PRIMARY KEY (tournament_id, team_id);


--
-- Name: tournaments tournaments_pkey; Type: CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.tournaments
    ADD CONSTRAINT tournaments_pkey PRIMARY KEY (tournament_id);


--
-- Name: venue_availability venue_availability_pkey; Type: CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.venue_availability
    ADD CONSTRAINT venue_availability_pkey PRIMARY KEY (availability_id);


--
-- Name: venues venues_pkey; Type: CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.venues
    ADD CONSTRAINT venues_pkey PRIMARY KEY (venue_id);


--
-- Name: matches matches_away_team_id_fkey; Type: FK CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.matches
    ADD CONSTRAINT matches_away_team_id_fkey FOREIGN KEY (away_team_id) REFERENCES tournament.teams(team_id) DEFERRABLE;


--
-- Name: matches matches_home_team_id_fkey; Type: FK CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.matches
    ADD CONSTRAINT matches_home_team_id_fkey FOREIGN KEY (home_team_id) REFERENCES tournament.teams(team_id) DEFERRABLE;


--
-- Name: matches matches_tournament_id_fkey; Type: FK CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.matches
    ADD CONSTRAINT matches_tournament_id_fkey FOREIGN KEY (tournament_id) REFERENCES tournament.tournaments(tournament_id) DEFERRABLE;


--
-- Name: matches matches_venue_id_fkey; Type: FK CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.matches
    ADD CONSTRAINT matches_venue_id_fkey FOREIGN KEY (venue_id) REFERENCES tournament.venues(venue_id) DEFERRABLE;


--
-- Name: teams teams_age_group_id_fkey; Type: FK CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.teams
    ADD CONSTRAINT teams_age_group_id_fkey FOREIGN KEY (age_group_id) REFERENCES tournament.agegroups(age_group_id) DEFERRABLE;


--
-- Name: teams teams_coach_id_fkey; Type: FK CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.teams
    ADD CONSTRAINT teams_coach_id_fkey FOREIGN KEY (coach_id) REFERENCES tournament.coaches(coach_id) DEFERRABLE;


--
-- Name: teams teams_division_id_fkey; Type: FK CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.teams
    ADD CONSTRAINT teams_division_id_fkey FOREIGN KEY (division_id) REFERENCES tournament.divisions(division_id) DEFERRABLE;


--
-- Name: tournament_points tournament_points_point_id_fkey; Type: FK CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.tournament_points
    ADD CONSTRAINT tournament_points_point_id_fkey FOREIGN KEY (point_id) REFERENCES tournament.points(point_id) DEFERRABLE;


--
-- Name: tournament_points tournament_points_tournament_id_fkey; Type: FK CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.tournament_points
    ADD CONSTRAINT tournament_points_tournament_id_fkey FOREIGN KEY (tournament_id) REFERENCES tournament.tournaments(tournament_id) DEFERRABLE;


--
-- Name: tournament_teams tournament_teams_team_id_fkey; Type: FK CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.tournament_teams
    ADD CONSTRAINT tournament_teams_team_id_fkey FOREIGN KEY (team_id) REFERENCES tournament.teams(team_id) DEFERRABLE;


--
-- Name: tournament_teams tournament_teams_tournament_id_fkey; Type: FK CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.tournament_teams
    ADD CONSTRAINT tournament_teams_tournament_id_fkey FOREIGN KEY (tournament_id) REFERENCES tournament.tournaments(tournament_id) DEFERRABLE;


--
-- Name: venue_availability venue_availability_tournament_id_fkey; Type: FK CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.venue_availability
    ADD CONSTRAINT venue_availability_tournament_id_fkey FOREIGN KEY (tournament_id) REFERENCES tournament.tournaments(tournament_id) DEFERRABLE;


--
-- Name: venue_availability venue_availability_venue_id_fkey; Type: FK CONSTRAINT; Schema: tournament; Owner: -
--

ALTER TABLE ONLY tournament.venue_availability
    ADD CONSTRAINT venue_availability_venue_id_fkey FOREIGN KEY (venue_id) REFERENCES tournament.venues(venue_id) DEFERRABLE;


--
-- PostgreSQL database dump complete
--

\unrestrict isCSiDRCDLau9KmP2dwaKkqqQsrTrOfVXVqJ5rA0RdfZZMgAcKToDfKrZPbmBHA

