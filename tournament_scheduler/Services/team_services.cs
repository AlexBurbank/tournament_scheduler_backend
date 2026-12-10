using tournament_scheduler.DatabaseLayer;
using tournament_scheduler.Interfaces;
using tournament_scheduler.Models;
using tournament_scheduler.Models.Requests;
using tournament_scheduler.Models.Responses;

namespace tournament_scheduler.Services
{
    public class team_services : Iteam_services
    {
        private readonly IDb _db;

        public team_services(IDb db)
        {
            _db = db;
        }

        // This method is here because maybe in the future I need to manipulate the database data and I don't to do it in the API
        public async Task createTeam(Create_team_request create_Team_Request)
        {
            await _db.createTeam(create_Team_Request);
        }

        // This method is here because maybe in the future I need to manipulate the database data and I don't to do it in the API
        public async Task<Edit_team_response> editTeam(int team_id, Edit_team_request edit_Team_Request)
        {
            var result = await _db.EditTeam(team_id, edit_Team_Request);

            if (result == null)
            {
                throw new Exception("Team does not exist");
            }

            return result;
        }

        // This method is here because maybe in the future I need to manipulate the database data and I don't to do it in the API
        public async Task DeleteTeam(int team_id)
        {
            await _db.DeleteTeam(team_id);
        }

        // This method is here because maybe in the future I need to manipulate the database data and I don't to do it in the API
        public async Task updateTeam(int team_id, int division_id, string division_name)
        {
            await _db.updateTeam(team_id, division_id, division_name);
        }
    }
}
