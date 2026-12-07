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

            if (tournament_details.Schedule_settings.format != "round_robin")
            {
                error_dto.ErrorMessage = "Invalid schedule format. Only round_robin is supported.";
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

            DateTime latest_end_time = new DateTime(2000, 1, 1);
            foreach (var game in teamGames)
            {
                if (game.end_time.CompareTo(latest_end_time) > 0) // current game time is later than latest_end_time
                {
                    latest_end_time = game.end_time;
                }
            }

            return proposed_time < latest_end_time.AddHours(4);
        }

        //public bool enoughVenueTime(List<(int, int)> tentative_schedule, List<int> venueAvailabilities, List<int> venueIds, List<List<List<(int, int)>>> games, int availabilityNeeded, int setupTimeBetweenMatches, int teamCooldownTime)
        //{
        //    List<List<(int, int)>> schedule_by_venue = new List<List<(int, int)>>();
        //    //var numGamesByVenue = _venue_services.Get_number_of_games_by_venue(venueAvailabilities, setupTimeBetweenMatches);

        //    tentative_schedule.RemoveAt(0);
        //    foreach (var venueAvailability in venueAvailabilities)
        //    {

        //    }

        //    var lastIndexSeen = 0;
        //    var numMinutesRestNeeded = 0;
        //    for (var i = 0; i < tentative_schedule.Count; i++)
        //    {
        //        for (var j = 0; j < tentative_schedule.Count; j++)
        //        {

        //            numMinutesRestNeeded = numMinutesRestNeeded + 
        //        }
        //    }

        //    var scheduleRound1 = new List<List<(int, int)>>();

        //    var match_scheduling_index = 0;
        //    var matchIndex = 0;


        //    var timeNeeded = 0;

        //    int numGames = games.Count;

        //    var matchesPerVenue = numGames / venueIds.Count; // Cannot have a match span multiple venues (int)
        //    var remainingMatches = numGames % venueIds.Count; // Gets any remainder

        //    List<int> venuesSlots = new List<int>();

        //    foreach (var venueAvailability in venueAvailabilities)
        //    {
        //        int venueAvailabilityMinutes = venueAvailability;

        //        venueAvailabilityMinutes = venueAvailabilityMinutes - 15; // Get the venue ready for first match

        //        int numVenueSlots = 0;

        //        while (venueAvailabilityMinutes > 15) // 15 for cleanup
        //        {
        //            venueAvailabilityMinutes = venueAvailabilityMinutes - 90 - 15;
        //            numVenueSlots++;
        //        }

        //        if (venueAvailabilityMinutes < 0)
        //        {
        //            numVenueSlots--;
        //        }

        //        venuesSlots.Add(numVenueSlots);
        //    }

        //    return true; // for now
        //}

        //public List<(int, int)>()
        //{
        //    for (var i = 0; i<ageGroupLength; i++)
        //    {

        //    }
        //}

        //    public List<List<int>> divide_schedule_by_venue()
        //{

        //}

        //public bool isBackToBack(int currentTeam, int previousTeam)
        //{
        //    return currentTeam == previousTeam;
        //}

        /*
    public bool enoughVenueTime(CreateTournamentRequest tournament_details)
    {
        int tournament_id = 1; // Default

        List<int> numEligibleSpots = new List<int>();

        var venueIndex = 0;
        foreach (var venue in venues)
        {

            numEligibleSpots.Add(0);
            venueIndex++;
        }

        foreach (var venue in venues)
        {
            var eligiblevenue_availability = numEligibleSpots.ElementAt(venueIndex);
            foreach (var slot in availability)
            {
                if (tournament_details.Schedule_settings.match_duration_minutes > slot.available_until - slot.available_from)
                {
                    return false;
                }
                else
                {
                    eligiblevenue_availability++;
                }
            }
            venueIndex++;
        }

        // Placeholder for venue time validation logic
        return true;
    }
    */


    }
}
