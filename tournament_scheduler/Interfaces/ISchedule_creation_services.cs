using tournament_scheduler.Models;
using tournament_scheduler.Models.Requests;

namespace tournament_scheduler.Interfaces
{
    public interface ISchedule_creation_services
    {
        Task<List<Game>> create_schedule(int tournament_id, Create_tournament_request tournament_details);
    }
}