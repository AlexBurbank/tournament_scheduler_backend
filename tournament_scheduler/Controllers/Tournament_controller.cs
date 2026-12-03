using Microsoft.AspNetCore.Mvc;
using tournament_scheduler.DatabaseLayer;
using tournament_scheduler.Models;
using tournament_scheduler.Models.Requests;
using tournament_scheduler.Models.Responses;

namespace tournament_scheduler.Controllers
{
    [ApiController]
    [Route("tournaments")]
    public class Tournament_controller : ControllerBase
    {
        private readonly IDb _db;

        public Tournament_controller(IDb db) // registered with app, replaces IDb with instance of db
        {
            _db = db;
        }

        [HttpGet]
        [Route("{tournament_id}/info")]
        public async Task<ObjectResult> Get_tournament_info([FromRoute] int tournament_id)
        {
            try
            {
                var tournament_info = await _db.getTournamentInfo();

                return StatusCode(200, tournament_info);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet]
        [Route("{tournament_id}/venues")]
        public async Task<ObjectResult> getVenues([FromRoute] int tournament_id)
        {
            try
            {
                var venue_info = await _db.getTournamentVenueInfo();

                return StatusCode(200, venue_info);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet]
        [Route("{tournament_id}/teams")]
        public async Task<ObjectResult> getTournamentTeams([FromRoute] int tournament_id)
        {
            try
            {
                var teams = await _db.getRegisteredTeams(); // TODO: Should be changed later to needing a tournament_id

                return StatusCode(200, teams);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost]
        [Route("{tournament_id}/schedule")]
        public ObjectResult createSchedule([FromRoute] int tournament_id, [FromBody] Create_tournament_request tournament_details)
        {
            IList<(int, int)> team_combinations = new List<(int, int)>(); // tuple of team IDs for each match
            for (int i = 0; i < tournament_details.Team_ids.Count(); i++)
            {
                for (int j = i + 1; j < tournament_details.Team_ids.Count(); j++) {
                    //Add combination
                    team_combinations.Add((tournament_details.Team_ids.ElementAt(i), tournament_details.Team_ids.ElementAt(j)));
                }
            }

            var validation_error = validation(tournament_id, tournament_details);
            if (!validation_error.Valid)
            {
                return StatusCode(400, validation_error);
            }

            var valid_combination = new List<int>();

            var tournament = new Create_tournament_response();

            // createSchedule(teams);

            return StatusCode(201, tournament);
        }

        private List<(string, string)> createSchedule(List<string> teams)
        {
            if (teams == null)
            {
                throw new Exception("teams cannot be empty");
            }

            if (teams.Count < 2)
            {
                throw new Exception("There must be at least 2 teams");
            }

            List<string> tempTeamOrder = new List<string>();
            var schedule = new List<(string, string)>();

            for (int i = 0; i < teams.Count; i++)
            {
                for (int j = 0; j < teams.Count; j++)
                {
                    tempTeamOrder = rotateArray(tempTeamOrder);

                    List<(string, string)> round = createRound(tempTeamOrder);
                    schedule.AddRange(round);
                }
            }

            return schedule;
        }

        private bool enoughVenueTime(List<int> venueAvailabilities, List<int> venueIds, int matches, int setupTimeBetweenMatches, int teamCooldownTime)
        {
            var timeNeeded = 0;

            var matchesPerVenue = matches / venueIds.Count; // Cannot have a match span multiple venues (int)
            var remainingMatches = matches % venueIds.Count; // Gets any remainder

            List<int> venuesSlots = new List<int>();

            foreach (var venueAvailability in venueAvailabilities)
            {
                int venueAvailabilityMinutes = venueAvailability;

                venueAvailabilityMinutes = venueAvailabilityMinutes - 15; // Get the venue ready for first match

                int numVenueSlots = 0;

                while (venueAvailabilityMinutes > 15) // 15 for cleanup
                {
                    venueAvailabilityMinutes = venueAvailabilityMinutes - 90 - 15;
                    numVenueSlots++;
                }

                if (venueAvailabilityMinutes < 0)
                {
                    numVenueSlots--;
                }

                venuesSlots.Add(numVenueSlots);
            }

            return true; // for now
        }

        private List<string> rotateArray(List<string> tempTeamOrder)
        {
            var firstTeam = tempTeamOrder.ElementAt(0);
            tempTeamOrder.RemoveAt(0);

            var secondTeam = tempTeamOrder.ElementAt(0);
            tempTeamOrder.RemoveAt(0);

            tempTeamOrder.Add(secondTeam);
            tempTeamOrder.Insert(0, firstTeam);

            return tempTeamOrder;
        }

        private List<(string, string)> createRound(List<string> tempTeamOrder)
        {
            var round = new List<(string, string)>();

            if (tempTeamOrder.Count < 2)
            {
                return round;
            }

            if (tempTeamOrder.Count >= 2)
            {
                round.Add((tempTeamOrder.ElementAt(0), tempTeamOrder.ElementAt(1)));
            }

            for (int i = 2; i < tempTeamOrder.Count / 2; i++)
            {
                round.Add((tempTeamOrder.ElementAt(i), tempTeamOrder.ElementAt(tempTeamOrder.Count - i)));
            }

            return round;
        }

        private error_dto validation(int tournament_id, Create_tournament_request tournament_details)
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
        /*
        private bool enoughVenueTime(CreateTournamentRequest tournament_details)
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
