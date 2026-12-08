using tournament_scheduler.Models;

namespace tournament_scheduler.Interfaces
{
    public interface ISchedule_populator_service
    {
        (List<Game>, List<(int, int)>) populate_schedule_with_teams(List<Game> tentativeSchedule, List<(int, int)> matchups);
    }
}