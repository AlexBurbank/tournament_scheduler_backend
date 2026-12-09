using Microsoft.AspNetCore.Mvc;
using tournament_scheduler.Interfaces;
using tournament_scheduler.Models;
using tournament_scheduler.Models.Requests;

namespace tournament_scheduler.Services
{
    public class Validation_services : IValidation_services
    {
        private readonly IVenue_services _venue_services;

        public Validation_services(IVenue_services venue_services)
        {
            _venue_services = venue_services;
        }

        public error_dto validate(int tournament_id, Create_tournament_request tournament_details)
        {
            error_dto error_dto = new error_dto();
            if (tournament_details == null)
            {
                error_dto.ErrorMessage = "Invalid request body";
                error_dto.Valid = false;
                return error_dto;
            }

            if (tournament_details.Team_ids == null || tournament_details.Team_ids.Count() == 0)
            {
                error_dto.ErrorMessage = "No team IDs provided";
                error_dto.Valid = false;
                return error_dto;
            }

            if (tournament_details.Team_ids.Count() < 2)
            {
                error_dto.ErrorMessage = "At least two team IDs are required";
                error_dto.Valid = false;
                return error_dto;
            }

            if (tournament_details.Venue_ids == null || tournament_details.Venue_ids.Count() == 0)
            {
                error_dto.ErrorMessage = "No venue IDs provided";
                error_dto.Valid = false;
                return error_dto;
            }

            var i = 0;
            foreach (var team_id in tournament_details.Team_ids)
            {
                if (team_id <= 0)
                {
                    error_dto.ErrorMessage = $"Error reading team id {i}: Invalid team ID";
                    error_dto.Valid = false;
                    return error_dto;
                }
                i++;
            }

            if (tournament_details.Schedule_settings?.format != "round_robin")
            {
                error_dto.ErrorMessage = "Invalid schedule format. Only round_robin is supported.";
                error_dto.Valid = false;
                return error_dto;
            }

            var settings = tournament_details.Schedule_settings;
            if (settings.match_duration_minutes <= 0 || settings.buffer_minutes < 0 ||
                settings.minimum_rest_minutes < 0 || string.IsNullOrWhiteSpace(settings.timezone))
            {
                error_dto.ErrorMessage = "Specify a positive match duration, nonnegative buffer and rest, and a timezone.";
                error_dto.Valid = false;
                return error_dto;
            }

            //EnoughVenueTime(tournament_details);

            error_dto.Valid = true;
            return error_dto;
        }

        public bool isCooldownIssue(List<Game> tentativeSchedule, int team, DateTime proposed_time)
        {
            List<Game> teamGames = new List<Game>();

            // Set aside the filled games slots this team has played for the date of the proposed time
            foreach (var game in tentativeSchedule)
            {
                if (game.home_team_id == 0)
                {
                    // No slot assignments so jump out
                    break;
                }

                if (team == game.home_team_id || team == game.away_team_id)
                {
                    if (game.start_time.Day == proposed_time.Day)
                    {
                        teamGames.Add(game);
                    }
                }
            }

            foreach (var game in teamGames)
            {
                var start_of_range = game.start_time.AddHours(-4);
                var end_of_range = game.end_time.AddHours(4);

                if (proposed_time >= start_of_range && proposed_time <= end_of_range)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
