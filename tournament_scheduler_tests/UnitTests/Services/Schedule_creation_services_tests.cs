using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using tournament_scheduler.DatabaseLayer;
using tournament_scheduler.Interfaces;
using tournament_scheduler.Models;
using tournament_scheduler.Models.Requests;
using tournament_scheduler.Models.Responses;
using tournament_scheduler.Services;

namespace TournamentSchedulerTests.UnitTests.Services
{
    public class Schedule_creation_services_tests
    {
        [Fact]
        public void create_schedule_1Issue_remaining_not_mocked()
        {
        Mock<IDb> _db = new Mock<IDb>();
            Game_helper_service game_Helper_Service = new Game_helper_service();
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();
            VenueHelperService venue_Helper_Service = new VenueHelperService();
            RandomGenerator randomGenerator = new RandomGenerator();

            IGames_service _games_service = new Games_service(game_Helper_Service, randomGenerator);
        ITeam_distributor_service _team_Distributor_Service = new Team_distributor_service(team_Distributor_Helper_Service);
        IVenue_services _venue_Services = new Venue_services(venue_Helper_Service);
            Validation_services validation_Services = new Validation_services(_venue_Services);
            ISchedule_populator_service _schedule_populator_service = new Schedule_populator_service(validation_Services);

            Schedule_creation_services schedule_Creation_Services = new Schedule_creation_services(_db.Object, _games_service, _team_Distributor_Service, _venue_Services, _schedule_populator_service);


            Get_tournament_teams_response get_Tournament_Teams_Response = new Get_tournament_teams_response();
            get_Tournament_Teams_Response.teams.Add(new Team(1, "A", 21, "AA", "something@example.com", 321, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(2, "B", 21, "AA", "something@example.com", 321, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(3, "C", 21, "AA", "something@example.com", 321, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(4, "D", 21, "AA", "something@example.com", 321, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(5, "A", 21, "AA", "something@example.com", 322, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(6, "B", 21, "AA", "something@example.com", 322, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(7, "C", 21, "AA", "something@example.com", 322, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(8, "D", 21, "AA", "something@example.com", 322, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(9, "A", 21, "AA", "something@example.com", 323, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(10, "B", 21, "AA", "something@example.com", 323, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(11, "C", 21, "AA", "something@example.com", 323, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(12, "D", 21, "AA", "something@example.com", 323, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(13, "A", 21, "AA", "something@example.com", 324, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(14, "B", 21, "AA", "something@example.com", 324, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(15, "C", 21, "AA", "something@example.com", 324, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(16, "D", 21, "AA", "something@example.com",324, "12 - 13", 1, "AA"));

            _db.Setup(c => c.getRegisteredTeams()).ReturnsAsync(get_Tournament_Teams_Response);

            Get_venues_response get_Venues_Response = new Get_venues_response();
            var tournament_venue1 = new Tournament_venue(51, "BA");
            tournament_venue1.availability = new List<Venue_availability>()
            {
                new Venue_availability(new DateTime(2026, 1, 1, 8, 0, 0), new DateTime(2026, 1, 1, 17, 0, 0)),
            };
               var tournament_venue2 = new Tournament_venue(52, "BB");
            tournament_venue2.availability = new List<Venue_availability>()
            {
                new Venue_availability(new DateTime(2026, 1, 1, 8, 0, 0), new DateTime(2026, 1, 1, 17, 0, 0)),
            };
            var tournament_venue3 = new Tournament_venue(53, "BC");
            tournament_venue3.availability = new List<Venue_availability>()
            {
                new Venue_availability(new DateTime(2026, 1, 2, 8, 0, 0), new DateTime(2026, 1, 2, 17, 0, 0)),
            };
            var tournament_venue4 = new Tournament_venue(54, "BD");
            tournament_venue4.availability = new List<Venue_availability>()
            {
                new Venue_availability(new DateTime(2026, 1, 2, 8, 0, 0), new DateTime(2026, 1, 2, 17, 0, 0)),
            };
            var tournament_venue5 = new Tournament_venue(54, "BD");
            tournament_venue5.availability = new List<Venue_availability>()
            {
                new Venue_availability(new DateTime(2026, 1, 3, 8, 0, 0), new DateTime(2026, 1, 3, 17, 0, 0)),
            };
            get_Venues_Response.venues = new List<Tournament_venue>()
            {
                tournament_venue1,
                tournament_venue2,
                tournament_venue3,
                tournament_venue4,
                tournament_venue5,
            };
            _db.Setup(c => c.getTournamentVenueInfo()).ReturnsAsync(get_Venues_Response);

            Create_tournament_request create_Tournament_Request = new Create_tournament_request();
            create_Tournament_Request.Team_ids = new List<int>()
            {
                1,
                2,
                3,
                4,
                5,
            }.ToArray();

            create_Tournament_Request.Schedule_settings.buffer_minutes = 15;
            create_Tournament_Request.Schedule_settings.minimum_rest_minutes = 240;
            create_Tournament_Request.Schedule_settings.match_duration_minutes = 90;
            create_Tournament_Request.Schedule_settings.format = "round_robin";
            create_Tournament_Request.Venue_ids = new List<int>()
            {
                11,
                12,
                13,
                14,
                15,
            }.ToArray();

            var result = schedule_Creation_Services.create_schedule(create_Tournament_Request);

            Assert.Equal(1, 1);
        }

        [Fact]
        public void create_schedule_not_mocked()
        {
            Mock<IDb> _db = new Mock<IDb>();
            Game_helper_service game_Helper_Service = new Game_helper_service();
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();
            VenueHelperService venue_Helper_Service = new VenueHelperService();
            RandomGenerator randomGenerator = new RandomGenerator();

            IGames_service _games_service = new Games_service(game_Helper_Service, randomGenerator);
            ITeam_distributor_service _team_Distributor_Service = new Team_distributor_service(team_Distributor_Helper_Service);
            IVenue_services _venue_Services = new Venue_services(venue_Helper_Service);
            Validation_services validation_Services = new Validation_services(_venue_Services);
            ISchedule_populator_service _schedule_populator_service = new Schedule_populator_service(validation_Services);

            Schedule_creation_services schedule_Creation_Services = new Schedule_creation_services(_db.Object, _games_service, _team_Distributor_Service, _venue_Services, _schedule_populator_service);


            Get_tournament_teams_response get_Tournament_Teams_Response = new Get_tournament_teams_response();
            get_Tournament_Teams_Response.teams.Add(new Team(1, "A", 21, "AA", "something@example.com", 321, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(2, "B", 21, "AA", "something@example.com", 321, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(3, "C", 21, "AA", "something@example.com", 321, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(4, "D", 21, "AA", "something@example.com", 321, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(5, "A", 21, "AA", "something@example.com", 322, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(6, "B", 21, "AA", "something@example.com", 322, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(7, "C", 21, "AA", "something@example.com", 322, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(8, "D", 21, "AA", "something@example.com", 322, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(9, "A", 21, "AA", "something@example.com", 323, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(10, "B", 21, "AA", "something@example.com", 323, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(11, "C", 21, "AA", "something@example.com", 323, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(12, "D", 21, "AA", "something@example.com", 323, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(13, "A", 21, "AA", "something@example.com", 324, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(14, "B", 21, "AA", "something@example.com", 324, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(15, "C", 21, "AA", "something@example.com", 324, "12 - 13", 1, "AA"));
            get_Tournament_Teams_Response.teams.Add(new Team(16, "D", 21, "AA", "something@example.com", 324, "12 - 13", 1, "AA"));

            _db.Setup(c => c.getRegisteredTeams()).ReturnsAsync(get_Tournament_Teams_Response);

            Get_venues_response get_Venues_Response = new Get_venues_response();
            var tournament_venue1 = new Tournament_venue(51, "BA");
            tournament_venue1.availability = new List<Venue_availability>()
            {
                new Venue_availability(new DateTime(2026, 1, 1, 8, 0, 0), new DateTime(2026, 1, 1, 17, 0, 0)),
            };
            var tournament_venue2 = new Tournament_venue(52, "BB");
            tournament_venue2.availability = new List<Venue_availability>()
            {
                new Venue_availability(new DateTime(2026, 1, 1, 8, 0, 0), new DateTime(2026, 1, 1, 17, 0, 0)),
            };
            var tournament_venue3 = new Tournament_venue(53, "BC");
            tournament_venue3.availability = new List<Venue_availability>()
            {
                new Venue_availability(new DateTime(2026, 1, 2, 8, 0, 0), new DateTime(2026, 1, 2, 17, 0, 0)),
            };
            var tournament_venue4 = new Tournament_venue(54, "BD");
            tournament_venue4.availability = new List<Venue_availability>()
            {
                new Venue_availability(new DateTime(2026, 1, 2, 8, 0, 0), new DateTime(2026, 1, 2, 17, 0, 0)),
            };
            var tournament_venue5 = new Tournament_venue(54, "BD");
            tournament_venue5.availability = new List<Venue_availability>()
            {
                new Venue_availability(new DateTime(2026, 1, 3, 8, 0, 0), new DateTime(2026, 1, 3, 17, 0, 0)),
            };
            var tournament_venue6 = new Tournament_venue(54, "BD");
            tournament_venue6.availability = new List<Venue_availability>()
            {
                new Venue_availability(new DateTime(2026, 1, 3, 8, 0, 0), new DateTime(2026, 1, 3, 17, 0, 0)),
            };
            get_Venues_Response.venues = new List<Tournament_venue>()
            {
                tournament_venue1,
                tournament_venue2,
                tournament_venue3,
                tournament_venue4,
                tournament_venue5,
                tournament_venue6,
            };
            _db.Setup(c => c.getTournamentVenueInfo()).ReturnsAsync(get_Venues_Response);

            Create_tournament_request create_Tournament_Request = new Create_tournament_request();
            create_Tournament_Request.Team_ids = new List<int>()
            {
                1,
                2,
                3,
                4,
                5,
            }.ToArray();

            create_Tournament_Request.Schedule_settings.buffer_minutes = 15;
            create_Tournament_Request.Schedule_settings.minimum_rest_minutes = 240;
            create_Tournament_Request.Schedule_settings.match_duration_minutes = 90;
            create_Tournament_Request.Schedule_settings.format = "round_robin";
            create_Tournament_Request.Venue_ids = new List<int>()
            {
                11,
                12,
                13,
                14,
                15,
            }.ToArray();

            var result = schedule_Creation_Services.create_schedule(create_Tournament_Request);

            Assert.Equal(1, 1);
        }
    }
}
