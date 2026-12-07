using System;
using System.Collections.Generic;
using System.Text;
using tournament_scheduler.Services;

namespace TournamentSchedulerTests.UnitTests.Services
{
    public class Team_distributor_helper_service_tests
    {
        [Fact]
        public void distribute_teams_evenly_3()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<int> teams = new List<int>()
            {
                1,
                2,
                3,
            };

            var expected_result = new List<List<int>>()
            {
                new List<int>()
                {
                    1,
                    2,
                    3,
                },
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_4()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<int> teams = new List<int>()
            {
                1,
                2,
                3,
                4,
            };

            var expected_result = new List<List<int>>()
            {
                new List<int>()
                {
                    1,
                    2,
                    3,
                    4,
                },
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_5()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<int> teams = new List<int>()
            {
                1,
                2,
                3,
                4,
                5,
            };

            var expected_result = new List<List<int>>()
            {
                new List<int>()
                {
                    1,
                    2,
                    3,
                    4,
                    5,
                },
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_8()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<int> teams = new List<int>()
            {
                1,
                2,
                3,
                4,
                5,
                6,
                7,
                8
            };

            var expected_result = new List<List<int>>()
            {
                new List<int>()
                {
                    1,
                    2,
                    3,
                    4,
                },
                new List<int>()
                {
                    5,
                    6,
                    7,
                    8,
                }
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_7()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<int> teams = new List<int>()
            {
                1,
                2,
                3,
                4,
                5,
                6,
                7
            };

            var expected_result = new List<List<int>>()
            {
                new List<int>()
                {
                    1,
                    2,
                    3,
                    4,
                },
                new List<int>()
                {
                    5,
                    6,
                    7
                }
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_9()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<int> teams = new List<int>()
            {
                1,
                2,
                3,
                4,
                5,
                6,
                7,
                8,
                9
            };

            var expected_result = new List<List<int>>()
            {
                new List<int>()
                {
                    1,
                    2,
                    3,
                },
                new List<int>()
                {
                    4,
                    5,
                    6,
                },
                new List<int>()
                {
                    7,
                    8,
                    9,
                },
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_10()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<int> teams = new List<int>()
            {
                1,
                2,
                3,
                4,
                5,
                6,
                7,
                8,
                9,
                10
            };
            var expected_result = new List<List<int>>()
            {
                new List<int>()
                {
                    1,
                    2,
                    3,
                    4,
                    5,
                },
                new List<int>()
                {
                    6,
                    7,
                    8,
                    9,
                    10,
                },
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_13()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<int> teams = new List<int>()
            {
                1,
                2,
                3,
                4,
                5,
                6,
                7,
                8,
                9,
                10,
                11,
                12,
                13
            };
            var expected_result = new List<List<int>>()
            {
                new List<int>()
                {
                    1,
                    2,
                    3,
                    4,
                    13,
                },
                new List<int>()
                {
                    5,
                    6,
                    7,
                    8,
                },
                new List<int>()
                {
                    9,
                    10,
                    11,
                    12,
                },
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }

        [Fact]
        public void distribute_teams_evenly_14()
        {
            Team_distributor_helper_service team_Distributor_Helper_Service = new Team_distributor_helper_service();

            List<int> teams = new List<int>()
            {
                1,
                2,
                3,
                4,
                5,
                6,
                7,
                8,
                9,
                10,
                11,
                12,
                13,
                14
            };
            var expected_result = new List<List<int>>()
            {
                new List<int>()
                {
                    1,
                    2,
                    3,
                    4,
                    13,
                },
                new List<int>()
                {
                    5,
                    6,
                    7,
                    8,
                    14,
                },
                new List<int>()
                {
                    9,
                    10,
                    11,
                    12,
                },
            };

            var result = team_Distributor_Helper_Service.distribute_teams_evenly(teams);

            Assert.Equal(expected_result, result);
        }
    }
}
