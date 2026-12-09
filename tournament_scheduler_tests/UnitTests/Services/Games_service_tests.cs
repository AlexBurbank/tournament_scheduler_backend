using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using tournament_scheduler.Interfaces;
using tournament_scheduler.Services;

namespace TournamentSchedulerTests.UnitTests.Services
{
    public class Games_service_tests
    {
        [Fact]
        public void interweaveGames()
        {
            RandomGenerator randomGenerator = new RandomGenerator();
            Game_helper_service game_Helper_Service = new Game_helper_service();
            Games_service games_Service = new Games_service(game_Helper_Service, randomGenerator);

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

        [Fact]
        public void scramble_matchups()
        {
            Mock<IRandomGenerator> randomGeneratorMock = new Mock<IRandomGenerator>();
            Game_helper_service game_Helper_Service = new Game_helper_service();
            Games_service games_Service = new Games_service(game_Helper_Service, randomGeneratorMock.Object);

            var machups = new List<(int, int)>();
            machups.Add((1, 2));
            machups.Add((1, 3));
            machups.Add((1, 4));
            machups.Add((1, 5));
            machups.Add((2, 3));
            machups.Add((2, 4));
            machups.Add((2, 5));
            machups.Add((3, 4));
            machups.Add((3, 5));
            machups.Add((4, 5));

            randomGeneratorMock.Setup(c => c.generateNumber(0, 9)).Returns(5);
            randomGeneratorMock.Setup(c => c.generateNumber(0, 8)).Returns(4);
            randomGeneratorMock.Setup(c => c.generateNumber(0, 7)).Returns(4);
            randomGeneratorMock.Setup(c => c.generateNumber(0, 6)).Returns(3);
            randomGeneratorMock.Setup(c => c.generateNumber(0, 5)).Returns(3);
            randomGeneratorMock.Setup(c => c.generateNumber(0, 4)).Returns(2);
            randomGeneratorMock.Setup(c => c.generateNumber(0, 3)).Returns(2);
            randomGeneratorMock.Setup(c => c.generateNumber(0, 2)).Returns(1);
            randomGeneratorMock.Setup(c => c.generateNumber(0, 1)).Returns(1);

            var result = games_Service.scramble_matchups(machups);

            var expectedMatchups = new List<(int, int)>();
            expectedMatchups.Add((2, 4));
            expectedMatchups.Add((2, 3));
            expectedMatchups.Add((2, 5));
            expectedMatchups.Add((1, 5));
            expectedMatchups.Add((3, 4));
            expectedMatchups.Add((1, 4));
            expectedMatchups.Add((3, 5));
            expectedMatchups.Add((1, 3));
            expectedMatchups.Add((4, 5));
            expectedMatchups.Add((1, 2));

            Assert.Equal(expectedMatchups, result);
        }
    }

    
}
