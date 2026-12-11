using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using tournament_scheduler.Models;
using tournament_scheduler.Services;

namespace TournamentSchedulerTests.UnitTests.Services
{
    public class Game_helper_services_tests
    {
        [Fact]
        public void create_games_for_division()
        {
            var game_helper_services = new Game_helper_service();

            var teams = new List<int>
            {
                1,
                2,
                3
            };

            var result = game_helper_services.create_games_for_division(teams);

            Assert.Equal(3, result.Count);
            Assert.Equal((1, 2), result[0]);
            Assert.Equal((1, 3), result[1]);
            Assert.Equal((2, 3), result[2]);
        }

        [Fact]
        public void create_games_for_division_with_real_ids()
        {
            var game_helper_services = new Game_helper_service();

            var teams = new List<int>
            {
                11,
                12,
                13
            };

            var result = game_helper_services.create_games_for_division(teams);

            Assert.Equal(3, result.Count);
            Assert.Equal((11, 12), result[0]);
            Assert.Equal((11, 13), result[1]);
            Assert.Equal((12, 13), result[2]);
        }
    }
}
