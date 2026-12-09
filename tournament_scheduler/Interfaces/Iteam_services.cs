using tournament_scheduler.Models.Requests;
using tournament_scheduler.Models.Responses;

namespace tournament_scheduler.Interfaces
{
    public interface Iteam_services
    {
        Task<Edit_team_response> editTeam(int team_id, Edit_team_request edit_Team_Request);
        Task<bool> DeleteTeam(int team_id);
        Task createTeam(Create_team_request create_Team_Request);
        Task updateTeam(int team_id, int division_id, string division_name);
    }
}