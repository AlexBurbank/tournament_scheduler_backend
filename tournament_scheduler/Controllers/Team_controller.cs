using Microsoft.AspNetCore.Mvc;
using Npgsql;
using tournament_scheduler.Interfaces;
using tournament_scheduler.Models.Requests;

namespace tournament_scheduler.Controllers
{
    [ApiController]
    [Route("teams")]
    public class Team_controller : ControllerBase
    {    
        private readonly Iteam_services _team_services;

        public Team_controller(Iteam_services team_Services) // registered with app, replaces ITournament_scheduler_services with instance of Tournament_scheduler_services
        {
            _team_services = team_Services;
        }

        [HttpPatch]
        [Route("{team_id}")]
        public async Task<ObjectResult> editTeam([FromRoute] int team_id, [FromBody] Edit_team_request edit_team_request)
        {
            try
            {
                var edit_team_response = await _team_services.editTeam(team_id, edit_team_request);

                return StatusCode(200, edit_team_response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpDelete("{team_id:int}")]
        public async Task<IActionResult> DeleteTeam([FromRoute] int team_id)
        {
            try
            {
                if (!await _team_services.DeleteTeam(team_id))
                    return NotFound(new { error = "Team not found." });

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
            catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.ForeignKeyViolation)
            {
                return Conflict(new { error = "This team is referenced by another record and cannot be deleted." });
            }
        }

        [HttpPost]
        [Route("create")]
        public async Task<ObjectResult> createTeam([FromBody] Create_team_request create_team_request)
        {
            try
            {
                await _team_services.createTeam(create_team_request);

                return StatusCode(200, "Team successfully created");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
