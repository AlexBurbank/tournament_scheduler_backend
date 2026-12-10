using Microsoft.AspNetCore.Mvc;
using tournament_scheduler.Interfaces;
using tournament_scheduler.Models.Requests;
using tournament_scheduler.Models.Responses;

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
        [Route("")]
        public async Task<ObjectResult> getTournamentInfo()
        {
            try
            {
                var tournament_info = await _tournament_scheduler_services.getTournamentInfo();

                return StatusCode(200, tournament_info);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet]
        [Route("{tournament_id}/info")]
        public async Task<ObjectResult> getTournamentInfo([FromRoute] int tournament_id)
        {
            try
            {
                var tournament_info = await _tournament_scheduler_services.getTournamentInfo();

                return StatusCode(200, tournament_info);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet]
        [Route("{tournament_id}/matches")]
        public async Task<ObjectResult> getTournamentPage([FromRoute] int tournament_id)
        {
            try
            {
                TournamentPageResponse tournament_info = await _tournament_scheduler_services.getTournamentPage(tournament_id);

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
                var venue_info = await _tournament_scheduler_services.getVenues(tournament_id);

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
                var teams = await _tournament_scheduler_services.getTournamentTeams(tournament_id); // TODO: Should be changed later to needing a tournament_id

                return StatusCode(200, teams);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpDelete]
        [Route("{tournament_id}/teams/{team_id}")]
        public async Task<ObjectResult> deleteTeam()
        {
            try
            {
                //await _team_services.createTeam(create_team_request);

                return StatusCode(200, "Team successfully deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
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
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
