using Microsoft.AspNetCore.Mvc;
using Npgsql;
using tournament_scheduler.Interfaces;
using tournament_scheduler.Models.Requests;

namespace tournament_scheduler.Controllers
{
    [ApiController]
    [Route("tournaments")]
    public class Tournament_controller : ControllerBase
    {
        private readonly ITournament_scheduler_services _tournament_scheduler_services;

        public Tournament_controller(ITournament_scheduler_services tournament_Scheduler_Services) // registered with app, replaces ITournament_scheduler_services with instance of Tournament_scheduler_services
        {
            _tournament_scheduler_services = tournament_Scheduler_Services;
        }

        [HttpGet]
        [Route("{tournament_id}/info")]
        public async Task<ObjectResult> getTournamentInfo([FromRoute] int tournament_id)
        {
            try
            {
                var tournament_info = await _tournament_scheduler_services.getTournamentInfo(tournament_id);

                return tournament_info is null
                    ? NotFound(new { error = "Tournament not found." })
                    : Ok(tournament_info);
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
                var venue_info = await _tournament_scheduler_services.getVenues(tournament_id);

                return venue_info is null ? NotFound(new { error = "Tournament not found." }) : Ok(venue_info);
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
                var teams = await _tournament_scheduler_services.getTournamentTeams(tournament_id); // TODO: Should be changed later to needing a tournament_id

                return teams is null ? NotFound(new { error = "Tournament not found." }) : Ok(teams);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTournaments()
        {
            return Ok(new { tournaments = await _tournament_scheduler_services.GetTournaments() });
        }

        [HttpDelete("{tournament_id:int}")]
        public async Task<IActionResult> DeleteTournament([FromRoute] int tournament_id)
        {
            try
            {
                await _tournament_scheduler_services.DeleteTournament(tournament_id);
                return NoContent();
            }
            // The deployed and repository procedures report a missing tournament with different SQL states.
            catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound ||
                (ex.SqlState == PostgresErrorCodes.RaiseException && ex.MessageText == $"Tournament {tournament_id} does not exist"))
            {
                return NotFound(new { error = "Tournament not found." });
            }
        }

        [HttpGet("{tournament_id:int}/matches")]
        public async Task<IActionResult> GetMatches([FromRoute] int tournament_id)
        {
            var matches = await _tournament_scheduler_services.GetTournamentMatches(tournament_id);
            if (matches is null)
                return NotFound(new { error = "Tournament not found." });

            return Ok(new { tournament_id, matches });
        }

        [HttpPost]
        [Route("{tournament_id}/schedule")]
        public async Task<ObjectResult> createSchedule([FromRoute] int tournament_id, [FromBody] Create_tournament_request tournament_details)
        {
            try
            {
                var schedule = await _tournament_scheduler_services.create_Schedule(tournament_id, tournament_details);

                return StatusCode(200, schedule);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
            catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.InvalidParameterValue)
            {
                return BadRequest(new { error = ex.MessageText });
            }
            catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.RaiseException)
            {
                return Conflict(new { error = ex.MessageText });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
