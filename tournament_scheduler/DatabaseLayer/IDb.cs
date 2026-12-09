using tournament_scheduler.Models;
using tournament_scheduler.Models.Requests;
using tournament_scheduler.Models.Responses;

namespace tournament_scheduler.DatabaseLayer
{
    public interface IDb
    {
        Task<Tournament_info> getTournamentInfo();
        Task<Get_venues_response> getTournamentVenueInfo();
        Task<Get_tournament_teams_response> getRegisteredTeams();
        Task<Edit_team_response> EditTeam(int team_id, Edit_team_request edit_Team_Request);
        Task DeleteTeam(int team_id);
        Task DeleteTournament(int tournament_id);
        Task putSchedule(int tournament_id, List<Game> schedule);
        Task createTeam(string team_name, int coach_id, int age_group_id, int division_id);
        Task updateTeam(int team_id, int division_id, string division_name);
    }
}