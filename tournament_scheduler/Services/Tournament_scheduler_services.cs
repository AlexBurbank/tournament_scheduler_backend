using Microsoft.AspNetCore.Mvc;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Xml.Schema;
using tournament_scheduler.DatabaseLayer;
using tournament_scheduler.Interfaces;
using tournament_scheduler.Models;
using tournament_scheduler.Models.Requests;
using tournament_scheduler.Models.Responses;

namespace tournament_scheduler.Services
{
    public class Tournament_scheduler_services : ITournament_scheduler_services
    {
        private readonly IDb _db;
        private readonly ISchedule_creation_services _schedule_Creation_Services;
        private readonly IValidation_services _validation_Services;

        public Tournament_scheduler_services(IDb db, ISchedule_creation_services schedule_Creation_Services, IValidation_services validation_Services)
        {
            _db = db;
            _schedule_Creation_Services = schedule_Creation_Services;
            _validation_Services = validation_Services;
        }

        // This method is here because maybe in the future I need to manipulate the database data and I don't to do it in the API
        public async Task<Tournament_info?> getTournamentInfo(int tournament_id)
        {
            return await _db.getTournamentInfo(tournament_id);
        }

        // This method is here because maybe in the future I need to manipulate the database data and I don't to do it in the API
        public async Task<Get_venues_response?> getVenues(int tournament_id)
        {
             return await _db.getTournamentVenueInfo(tournament_id);
        }

        // This method is here because maybe in the future I need to manipulate the database data and I don't to do it in the API
        public async Task<Get_tournament_teams_response?> getTournamentTeams(int tournament_id)
        {
             return await _db.getRegisteredTeams(tournament_id);
        }

        // This method is here because maybe in the future I need to manipulate the database data and I don't to do it in the API
        public async Task<Edit_team_response> editTeam(int team_id, Edit_team_request edit_Team_Request)
        {
            return await _db.EditTeam(team_id, edit_Team_Request);
        }

        // This method is here because maybe in the future I need to manipulate the database data and I don't to do it in the API
        public async Task DeleteTeam(int team_id)
        {
            await _db.DeleteTeam(team_id);
        }

        // This method is here because maybe in the future I need to manipulate the database data and I don't to do it in the API
        public async Task DeleteTournament(int tournament_id)
        {
            await _db.DeleteTournament(tournament_id);
        }

        public async Task<List<Game>> create_Schedule(int tournament_id, Create_tournament_request tournament_details)
        {
            IList<(int, int)> team_combinations = new List<(int, int)>(); // tuple of team IDs for each match

            var validation_result = _validation_Services.validate(tournament_id, tournament_details);
            if (!validation_result.Valid)
            {
                throw new Exception(validation_result.ErrorMessage);
            }

            var schedule = await _schedule_Creation_Services.create_schedule(tournament_id, tournament_details); // TODO: This is a placeholder for now, but will be changed to the actual matches in the future

            List<Venue_availability> venue_availabilities;
            List<List<List<int>>> matches;
            await _db.putSchedule(tournament_id, schedule);
            //var enough_venue_time = _validation_Services.enoughVenueTime(tentitive_schedule, venue_availabilities, tournament_details.Venue_ids, matches, );
            //if (!enough_venue_time)
            //{
            //    throw new Exception("Not enough venue time available for the tournament.");
            //}

            return schedule;
        }
    }
}
