using System.Text.RegularExpressions;

namespace MyPracticalTask.Models
{
    public class FixtureViewModel
    {
        public List<MatchModel> Matches { get; set; }
        public List<string> Dates { get; set; }
        public string SelectedDate { get; set; }
    }
}
