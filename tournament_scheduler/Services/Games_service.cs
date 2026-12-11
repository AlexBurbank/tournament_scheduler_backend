using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Numerics;
using tournament_scheduler.Interfaces;

namespace tournament_scheduler.Services
{
    public class Games_service : IGames_service
    {
        private readonly IGame_helper_service _game_helper_service;
        private readonly IRandomGenerator _randomGenerator;

        public Games_service(IGame_helper_service game_Helper_Service, IRandomGenerator randomGenerator)
        {
            _game_helper_service = game_Helper_Service;
            _randomGenerator = randomGenerator;
        }
        public List<List<List<(int, int)>>> createAllGames(List<List<List<int>>> teams)
        {
            var all_games = new List<List<List<(int, int)>>>();

            for (var i = 0; i < teams.Count; i++)
            {
                all_games.Add(new List<List<(int, int)>>());
            }

            for (var i = 0; i < teams.Count; i++)
            {
                for (var j = 0; j < teams[i].Count; j++) // Division count in each age group
                {
                    var division_matchups = _game_helper_service.create_games_for_division(teams[i][j]);

                    all_games[i].Add(division_matchups);
                }
            }

            return all_games;
        }

        public List<(int, int)> interweaveGames(List<List<List<(int, int)>>> games)
        {
            var tentitive_schedule = new List<(int, int)>();
            int numGames = 0;

            for (int i = 0; i < games.Count; i++)
            {
                for (int j = 0; j < games[i].Count; j++) // Division count in each age group
                {
                    for (int k = 0; k < games[i][j].Count; k++) // Match count in each division
                    {
                        numGames++;
                    }
                }
            }

            for (int i = 0; i < numGames; i++)
            {
                tentitive_schedule.Add((0, 0));
            }

            List<List<(int, int)>> divisions = new List<List<(int, int)>>();

            foreach (var ageGroup in games)
            {
                foreach (var division in ageGroup)
                {
                    divisions.AddRange(division);
                }
            }

            for (int divisionNum = 0; divisionNum < divisions.Count; divisionNum++)
            {
                var division = divisions[divisionNum];
                for (int matchNumInDivision = 0; matchNumInDivision < division.Count; matchNumInDivision++)
                {
                    tentitive_schedule[divisionNum + (matchNumInDivision * divisions.Count)] = division[matchNumInDivision];
                }
            }

            var schedule = new List<(int, int)>();

            return tentitive_schedule;
        }

        public List<(int, int)> scramble_matchups(List<(int, int)> populationMatchups)
        {
            var newMatchups = new List<(int, int)>();


            while (populationMatchups.Count > 0)
            {
                if (populationMatchups.Count > 1)
                {
                    int randomNumber = _randomGenerator.generateNumber(0, populationMatchups.Count - 1);

                    newMatchups.Add(populationMatchups[randomNumber]);
                    populationMatchups.RemoveAt(randomNumber);
                }
                else
                {
                    newMatchups.Add(populationMatchups[0]);
                    populationMatchups.RemoveAt(0);
                }
            }

            return newMatchups;
        }
    }

    public class RandomGenerator() : IRandomGenerator
    {
        private readonly Random _randomNumberGenerator = new Random();

        public int generateNumber(int min, int max)
        {
            return _randomNumberGenerator.Next(0, max);
        }
    }
}
