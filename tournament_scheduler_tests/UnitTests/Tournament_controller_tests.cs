using Moq;
using tournament_scheduler.Controllers;
using tournament_scheduler.DatabaseLayer;
using tournament_scheduler.Models;
using tournament_scheduler.Models.Responses;

namespace TournamentSchedulerTests.UnitTests
{
    public class Tournament_controller_tests
	{
		[Fact]
		public void test_get_tournament_info()
		{
			Mock<IDb> mockDb = new Mock<IDb>();

			List<Scoring_rule> scoringRules = new List<Scoring_rule>
			{
				new Scoring_rule("Win", 3),
				new Scoring_rule("Draw", 1),
				new Scoring_rule("Loss", 0)
			};

			var tournament_info = new Tournament_info(1, "Test Tournament", DateTime.Now, DateTime.Now.AddDays(2), scoringRules);

			mockDb.Setup(c => c.getTournamentInfo()).ReturnsAsync(tournament_info);

			var controller = new Tournament_controller(mockDb.Object);

			var result = controller.Get_tournament_info(1);

			Assert.NotNull(result);
			Assert.Equal(200, result.Result.StatusCode);
			Assert.Equal(tournament_info, result.Result.Value);
		}

		[Fact]
		public void test_get_tournament_venues_success()
		{
			Mock<IDb> mockDb = new Mock<IDb>();

			var venues = new Get_venues_response();

			var tournament_venue = new Tournament_venue("Venue A");
			tournament_venue.availability = new List<Venue_availability>
			{
				new Venue_availability(DateTime.Now, DateTime.Now.AddHours(2))
			};

			venues.venues = new List<Tournament_venue>
			{
				tournament_venue
			};

			mockDb.Setup(c => c.getTournamentVenueInfo()).ReturnsAsync(venues);

			var controller = new Tournament_controller(mockDb.Object);

			var result = controller.getVenues(1);

			Assert.NotNull(result);
			Assert.Equal(200, result.Result.StatusCode);
			Assert.Equal(venues, result.Result.Value);
		}

		[Fact]
        public void test_get_tournament_teams_success()
        {
            Mock<IDb> mockDb = new Mock<IDb>();

            var teams = new Get_tournament_teams_response();

            teams.teams = new List<Team>
            {
                new Team(1, "Team A", 101, "Coach A", 1, "U10", 1, "Division 1"),
                new Team(2, "Team B", 102, "Coach B", 1, "U10", 1, "Division 1")
            };

            mockDb.Setup(c => c.getRegisteredTeams()).ReturnsAsync(teams);

            var controller = new Tournament_controller(mockDb.Object);

            var result = controller.getTournamentTeams(1);

            Assert.NotNull(result);
            Assert.Equal(200, result.Result.StatusCode);
            Assert.Equal(teams, result.Result.Value);
        }
	}
}
