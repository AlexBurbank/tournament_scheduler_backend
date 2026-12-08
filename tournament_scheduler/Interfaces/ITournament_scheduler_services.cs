using tournament_scheduler.Models;
using tournament_scheduler.Models.Requests;
using tournament_scheduler.Models.Responses;

namespace tournament_scheduler.Interfaces
{
    public interface ITournament_scheduler_services
    {
        Task<List<Game>> create_Schedule(int tournament_id, Create_tournament_request tournament_details);
        Task<Edit_team_response> editTeam(int team_id, Edit_team_request edit_Team_Request);
        Task<Tournament_info?> getTournamentInfo(int tournament_id);
        Task<Get_tournament_teams_response?> getTournamentTeams(int tournament_id);
        Task<Get_venues_response?> getVenues(int tournament_id);
    }
}