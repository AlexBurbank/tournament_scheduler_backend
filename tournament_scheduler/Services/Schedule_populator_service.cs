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

        public (List<Game>, List<(int, int)>) populate_schedule_with_teams(List<Game> tentativeSchedule, List<(int, int)> matchups)
        {
            var masterMatchupsList = matchups;
            var slots = tentativeSchedule; // Slots we have to fill
            var issues = new List<(int, int)>();
            var currentMatchupIndex = 0;
            var currentIssueIndex = 0;
            var workingMasterMatchListNow = true;

            for (var i = 0; i < slots.Count; i++)
            {
                if (i == 0)
                {
                    // No matches added yet - first match
                    slots[i].home_team_id = masterMatchupsList[currentMatchupIndex].Item1;
                    slots[i].away_team_id = masterMatchupsList[currentMatchupIndex].Item2;
                    currentMatchupIndex++;
                }
                else
                {
                    // At least 1 match added to the slots
                    if (issues.Count > 0)
                    {
                        // Make decision whether to work issues list or main list because issues exist in issues list
                        workingMasterMatchListNow = false;
                    }
                    else if (currentMatchupIndex >= masterMatchupsList.Count)
                    {
                        break;
                    }

                    if (workingMasterMatchListNow)
                    {
                        // Working main list - validate matchup where the current index for this list is
                        var cooldown1 = _validation_Services.isCooldownIssue(slots, masterMatchupsList[currentMatchupIndex].Item1, slots[i].start_time);
                        var cooldown2 = _validation_Services.isCooldownIssue(slots, masterMatchupsList[currentMatchupIndex].Item2, slots[i].start_time);

                        if (cooldown1 || cooldown2)
                        {
                            // There is a validation issue with the above matchup - cannot add to slot
                            issues.Add(masterMatchupsList[currentMatchupIndex]);
                            currentMatchupIndex++;

                            // fill the open slot with an item in the master list
                            // Set a new index for remaining matchups to the index where the current index is - note: we were incremented to the next matchup in the line above this
                            for (var remainMatchesIndex = currentMatchupIndex; remainMatchesIndex < masterMatchupsList.Count; remainMatchesIndex++)
                            {
                                // Working main list - validate matchup where the remaining index for this list is
                                var remainingCooldown1 = _validation_Services.isCooldownIssue(slots, masterMatchupsList[remainMatchesIndex].Item1, slots[i].start_time);
                                var remainingCooldown2 = _validation_Services.isCooldownIssue(slots, masterMatchupsList[remainMatchesIndex].Item2, slots[i].start_time);

                                if (remainingCooldown1 || remainingCooldown2)
                                {
                                    // There is a validation issue with the above matchup - cannot add to slot
                                    issues.Add(masterMatchupsList[remainMatchesIndex]);
                                    currentMatchupIndex++;
                                }
                                else
                                {
                                    // No validation issues with the remaining matchup we are examining - filling the slot with remaining index
                                    slots[i].home_team_id = masterMatchupsList[remainMatchesIndex].Item1;
                                    slots[i].away_team_id = masterMatchupsList[remainMatchesIndex].Item2;
                                    currentMatchupIndex++;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            // No validation issues with the current matchup we are examining - filling the slot with current index
                            slots[i].home_team_id = masterMatchupsList[currentMatchupIndex].Item1;
                            slots[i].away_team_id = masterMatchupsList[currentMatchupIndex].Item2;
                            currentMatchupIndex++;
                        }
                    }
                    else
                    {
                        // Working issues list
                        // Start working issues list at first issue
                        var cooldown1 = _validation_Services.isCooldownIssue(slots, issues[currentIssueIndex].Item1, slots[i].start_time);
                        var cooldown2 = _validation_Services.isCooldownIssue(slots, issues[currentIssueIndex].Item2, slots[i].start_time);

                        if (cooldown1 || cooldown2)
                        {
                            // Already looked at first issue and it failed so + 1 points to the next issue
                            for (var issueAnalised = currentIssueIndex + 1; issueAnalised < issues.Count; issueAnalised++)
                            {
                                var issueCooldown1 = _validation_Services.isCooldownIssue(slots, issues[issueAnalised].Item1, slots[i].start_time);
                                var issueCooldown2 = _validation_Services.isCooldownIssue(slots, issues[issueAnalised].Item2, slots[i].start_time);

                                // If it fails then it goes to the next issue or fall out of the loop
                                if (!(issueCooldown1 || issueCooldown2))
                                {
                                    // No validation issues with the issue matchup we are examining - filling the slot with analised issue index
                                    slots[i].home_team_id = issues[issueAnalised].Item1;
                                    slots[i].away_team_id = issues[issueAnalised].Item2;

                                    // Remove issue from issues list
                                    issues.RemoveAt(issueAnalised);
                                }    
                            }
                            // We need to check if the slot was filled
                            if (slots[i].home_team_id == 0)
                            {
                                // not filled, need to switch to master list
                                for (var current_master_index = currentMatchupIndex; current_master_index < masterMatchupsList.Count; current_master_index++)
                                {
                                    // Go back to working master list at current index to try to fill the empty slot
                                    var masterRemainingCooldown1 = _validation_Services.isCooldownIssue(slots, masterMatchupsList[current_master_index].Item1, slots[i].start_time);
                                    var masterRemainingCooldown2 = _validation_Services.isCooldownIssue(slots, masterMatchupsList[current_master_index].Item2, slots[i].start_time);

                                    if (masterRemainingCooldown1 || masterRemainingCooldown2)
                                    {
                                        // There is a validation issue with the above matchup - cannot add to slot
                                        issues.Add(masterMatchupsList[current_master_index]);
                                        currentMatchupIndex++;
                                    }
                                    else
                                    {
                                        // No validation issues with the remaining matchup we are examining - filling the slot with remaining index
                                        slots[i].home_team_id = masterMatchupsList[current_master_index].Item1;
                                        slots[i].away_team_id = masterMatchupsList[current_master_index].Item2;
                                        currentMatchupIndex++;
                                        break;
                                    }
                                }
                            }
                        }
                        else
                        {
                            // No validation issues with the issue matchup we are examining - filling the slot with current issue index
                            slots[i].home_team_id = issues[currentIssueIndex].Item1;
                            slots[i].away_team_id = issues[currentIssueIndex].Item2;

                            // Remove issue from issues list
                            issues.RemoveAt(currentIssueIndex);
                        }
                    }
                    
                }
            }

            return (slots, issues);
        }
    }
}
