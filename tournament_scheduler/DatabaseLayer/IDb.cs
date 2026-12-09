using tournament_scheduler.Models;
using tournament_scheduler.Models.Requests;
using tournament_scheduler.Models.Responses;

namespace tournament_scheduler.DatabaseLayer
{
    public interface IDb
    {
        Task<List<Tournament_summary>> GetTournaments();
        Task<List<Game>?> GetTournamentMatches(int tournament_id);
        Task<Tournament_info?> getTournamentInfo(int tournament_id);
        Task<Get_venues_response?> getTournamentVenueInfo(int tournament_id);
        Task<Get_tournament_teams_response?> getRegisteredTeams(int tournament_id, bool includeAllTeams = true);
        Task<Edit_team_response> EditTeam(int team_id, Edit_team_request edit_Team_Request);
        Task<bool> DeleteTeam(int team_id);
        Task DeleteTournament(int tournament_id);
        Task<int> putSchedule(int tournament_id, Create_tournament_request request, List<Game> schedule);
        Task createTeam(Create_team_request create_Team_Request);
        Task updateTeam(int team_id, int division_id, string division_name);
    }
}