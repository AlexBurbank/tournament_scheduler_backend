using System;
using System.Collections.Generic;
using System.Text;
using tournament_scheduler.Services;

namespace TournamentSchedulerTests.UnitTests.Services
{
    public class Games_service_tests
    {
        [Fact]
        public void interweaveGames()
        {
            Game_helper_service game_Helper_Service = new Game_helper_service();
            Games_service games_Service = new Games_service(game_Helper_Service);

            var games = new List<List<List<(int, int)>>>();
            var age_group = new List<List<(int, int)>>();
            var division = new List<(int, int)>();
            division.Add((1, 2));
            division.Add((2, 3));
            division.Add((1, 3));
            age_group.Add(division);

            var division2 = new List<(int, int)>();
            division2.Add((11, 12));
            division2.Add((12, 13));
            division2.Add((11, 13));
            age_group.Add(division2);

            games.Add(age_group);

            var tentative_schedule = games_Service.interweaveGames(games);

            Assert.Equal(6, tentative_schedule.Count);
            Assert.Equal((1, 2), tentative_schedule[0]);
            Assert.Equal((11, 12), tentative_schedule[1]);
            Assert.Equal((2, 3), tentative_schedule[2]);
            Assert.Equal((12, 13), tentative_schedule[3]);
            Assert.Equal((1, 3), tentative_schedule[4]);
            Assert.Equal((11, 13), tentative_schedule[5]);
        }
    }
}
