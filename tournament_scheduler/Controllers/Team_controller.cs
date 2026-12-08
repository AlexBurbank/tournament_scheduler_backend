using Microsoft.AspNetCore.Mvc;
using tournament_scheduler.Interfaces;
using tournament_scheduler.Models.Requests;

namespace tournament_scheduler.Controllers
{
    [ApiController]
    [Route("teams")]
    public class Team_controller : ControllerBase
    {    
        private readonly ITournament_scheduler_services _tournament_scheduler_services;

        public Team_controller(ITournament_scheduler_services tournament_Scheduler_Services) // registered with app, replaces ITournament_scheduler_services with instance of Tournament_scheduler_services
        {
            _tournament_scheduler_services = tournament_Scheduler_Services;
        }

        [HttpPatch]
        [Route("{team_id}")]
        public async Task<ObjectResult> editTeam([FromRoute] int team_id, [FromBody] Edit_team_request edit_team_request)
        {
            try
            {
                var edit_team_response = await _tournament_scheduler_services.editTeam(team_id, edit_team_request); // TODO: Should be changed later to needing a tournament_id

                return StatusCode(200, edit_team_response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
