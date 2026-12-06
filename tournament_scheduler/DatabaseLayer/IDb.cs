using tournament_scheduler.Models;
using tournament_scheduler.Models.Responses;

namespace tournament_scheduler.DatabaseLayer
{
    public interface IDb
    {
        Task<Tournament_info> getTournamentInfo();
        Task<Get_venues_response> getTournamentVenueInfo();
        Task<Get_tournament_teams_response> getRegisteredTeams();
    }
}