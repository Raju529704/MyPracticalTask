using Microsoft.AspNetCore.Mvc;
using MyPracticalTask.Models;
using MyPracticalTask.Service;
using System.Globalization;
using System.Threading.Tasks;

namespace MyPracticalTask.Controllers
{
    public class BetBuilderController : Controller
    {
        private readonly BetBuilderService _service;

        public BetBuilderController(BetBuilderService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(string selectedDate)
        {
            ViewData["Title"] = "Bet Builder";

            if (string.IsNullOrEmpty(selectedDate))
            {
                selectedDate = DateTime.UtcNow.ToString("dd/MM/yyyy");
            }

            var fixtures = await _service.GetFixturesAsync();

            TimeZoneInfo indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            var selectedFixtures = fixtures.Where(f =>
            {
                DateTime matchDateUtc = f.MatchDate; 
                DateTime matchDateIst = TimeZoneInfo.ConvertTimeFromUtc(matchDateUtc, indiaTimeZone);
                return matchDateIst.ToString("dd/MM/yyyy") == selectedDate;
            }).ToList();

            var viewModel = new FixtureViewModel
            {
                Matches = selectedFixtures,
                Dates = GetUpcomingDates(),
                SelectedDate = selectedDate
            };

            return View(viewModel);
        }




        private List<string> GetUpcomingDates()
        {
            var dates = new List<string>();
            for (int i = 0; i < 7; i++) 
            {
                dates.Add(DateTime.UtcNow.AddDays(i).ToString("dd/MM/yyyy"));
            }
            return dates;
        }



        public async Task<IActionResult> MatchDetails(int matchId)
        {
            //var match = await _service.GetMatchDetailsAsync(matchId);
            var markets = await _service.GetMarketsAsync();
            var legs = await _service.GetSelectionsAsync();

            var bet = await _service.GetBetBuilderBetsAsync(matchId, markets[0].MarketId, legs[0].selectionId);

            var viewModel = new BetBuilderViewModel
            {
                //Match = match,
                Markets = markets,
                Legs = legs,
                Bet = bet
            };

            return PartialView("_MatchDetailPartial", viewModel);
        }


    }
}
