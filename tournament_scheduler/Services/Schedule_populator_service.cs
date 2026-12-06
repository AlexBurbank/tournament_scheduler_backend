using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using tournament_scheduler.Interfaces;
using tournament_scheduler.Models;

namespace tournament_scheduler.Services
{
    public class Schedule_populator_service : ISchedule_populator_service
    {
        private readonly IValidation_services _validation_Services;

        public Schedule_populator_service(IValidation_services validation_Services)
        {
            _validation_Services = validation_Services;
        }

        public List<Game> populate_schedule_with_teams(List<Game> tentativeSchedule, List<(int, int)> matchups)
        {
            var issues = new List<(int, int)>();

            for (var i = 0; i < tentativeSchedule.Count; i++)
            {
                if (i > 0)
                {
                    //bool backToBack1 = _validation_Services.isBackToBack(matchups[i].Item1, matchups[i - 1].Item1);
                    //bool backToBack2 = _validation_Services.isBackToBack(matchups[i].Item2, matchups[i - 1].Item2);

                    //var cooldown1 = _validation_Services.isCooldownIssue(tentativeSchedule, matchups[i].Item1, tentativeSchedule[i].start_time);
                    //var cooldown2 = _validation_Services.isCooldownIssue(tentativeSchedule, matchups[i].Item2, tentativeSchedule[i].start_time);

                    //if (cooldown1 || cooldown2)
                    //{
                    //    issues.Add(matchups[i]);
                    //}
                }


                tentativeSchedule[i].home_team_id = matchups[i].Item1;
                tentativeSchedule[i].away_team_id = matchups[i].Item2;
            }

            return tentativeSchedule;
        }
    }
}
