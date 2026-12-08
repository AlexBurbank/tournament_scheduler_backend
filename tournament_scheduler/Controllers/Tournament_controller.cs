using Microsoft.AspNetCore.Mvc;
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

                return venue_info is null
                    ? NotFound(new { error = "Tournament not found." })
                    : Ok(venue_info);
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
                var teams = await _tournament_scheduler_services.getTournamentTeams(tournament_id);

                return teams is null
                    ? NotFound(new { error = "Tournament not found." })
                    : Ok(teams);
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
            try
            {
                var schedule = _tournament_scheduler_services.create_Schedule(tournament_id, tournament_details);

                return StatusCode(200, schedule);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
