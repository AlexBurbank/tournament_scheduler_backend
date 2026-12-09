using tournament_scheduler.Models;
using tournament_scheduler.Models.Requests;
using tournament_scheduler.Models.Responses;

namespace tournament_scheduler.Interfaces
{
    public interface ITournament_scheduler_services
    {
        Task<List<Tournament_summary>> GetTournaments();
        Task DeleteTournament(int tournament_id);
        Task<List<Game>?> GetTournamentMatches(int tournament_id);
        Task<Create_schedule_response> create_Schedule(int tournament_id, Create_tournament_request tournament_details);
        Task<Tournament_info?> getTournamentInfo(int tournament_id);
        Task<Get_tournament_teams_response?> getTournamentTeams(int tournament_id);
        Task<Get_venues_response?> getVenues(int tournament_id);
    }
}