using System;
using System.Collections.Generic;
using System.Text;
using tournament_scheduler.Models;
using tournament_scheduler.Services;

namespace TournamentSchedulerTests.UnitTests.Services
{
    public class Team_distributor_helper_service_tests
    {
        // These tests have a reference error but are right otherwise
        [Fact]
        public void distribute_teams_evenly_3()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<Team> teams = new List<Team>()
            {
                new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
            };

            var expected_result = new List<List<Team>>()
            {
                new List<Team>()
                {
                    new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_4()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<Team> teams = new List<Team>()
            {
                new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
            };

            var expected_result = new List<List<Team>>()
            {
                new List<Team>()
                {
                    new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_5()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<Team> teams = new List<Team>()
            {
                new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                new Team(5, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
            };

            var expected_result = new List<List<Team>>()
            {
                new List<Team>()
                {
                    new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(5, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_8()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<Team> teams = new List<Team>()
            {
                new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(5, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(6, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(7, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(8, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
            };

            var expected_result = new List<List<Team>>()
            {
                new List<Team>()
                {
                    new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
                new List<Team>()
                {
                    new Team(6, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(7, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(8, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(9, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                }
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_7()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<Team> teams = new List<Team>()
            {
                new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(5, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(6, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(7, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
            };

            var expected_result = new List<List<Team>>()
            {
                new List<Team>()
                {
                    new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
                new List<Team>()
                {
                    new Team(5, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(6, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(7, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                }
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_9()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<Team> teams = new List<Team>()
            {
                new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(5, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(6, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(7, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(8, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(9, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
            };

            var expected_result = new List<List<Team>>()
            {
                new List<Team>()
                {
                    new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
                new List<Team>()
                {
                    new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(5, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(6, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
                new List<Team>()
                {
                    new Team(7, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(8, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(9, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_10()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<Team> teams = new List<Team>()
            {
                new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(5, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(6, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(7, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(8, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(9, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(10, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
            };
            var expected_result = new List<List<Team>>()
            {
                new List<Team>()
                {
                    new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(5, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
                new List<Team>()
                {
                    new Team(6, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(7, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(8, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(9, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(10, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_13()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<Team> teams = new List<Team>()
            {
                new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(5, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                new Team(6, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(7, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(8, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(9, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(10, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(11, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(12, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(13, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
            };
            var expected_result = new List<List<Team>>()
            {
                new List<Team>()
                {
                    new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(13, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
                new List<Team>()
                {
                    new Team(5, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(6, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(7, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(8, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
                new List<Team>()
                {
                    new Team(9, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(10, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(11, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(12, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_14()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<Team> teams = new List<Team>()
            {
                new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(5, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(6, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(7, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(8, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(9, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(10, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(11, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(12, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(13, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(14, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
            };
            var expected_result = new List<List<Team>>()
            {
                new List<Team>()
                {
                    new Team(1, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(2, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(3, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(4, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(13, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
                new List<Team>()
                {
                    new Team(5, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(6, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(7, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(8, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(14, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
                new List<Team>()
                {
                    new Team(9, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(10, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(11, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                    new Team(12, "A", 1, "A", "something@example.com", 1, "A", 1, "A"),
                },
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }
    }
}
