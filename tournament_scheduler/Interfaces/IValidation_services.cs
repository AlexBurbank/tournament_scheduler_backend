using tournament_scheduler.Models;
using tournament_scheduler.Models.Requests;

namespace tournament_scheduler.Interfaces
{
    public interface IValidation_services
    {
        //bool enoughVenueTime(List<(int, int)> schedule, List<int> venueAvailabilities, List<int> venueIds, List<List<List<(int, int)>>> matches, int availabilityNeeded, int setupTimeBetweenMatches, int teamCooldownTime);
        //bool isBackToBack(int currentTeam, int previousTeam);
        bool isCooldownIssue(List<Game> tentativeSchedule, int team, DateTime proposed_time);
        error_dto validate(int tournament_id, Create_tournament_request tournament_details);
    }
}