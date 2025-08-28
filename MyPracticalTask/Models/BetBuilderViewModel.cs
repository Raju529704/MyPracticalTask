using System.Text.RegularExpressions;

namespace MyPracticalTask.Models
{
    public class BetBuilderViewModel
    {
        //public MatchModel Match { get; set; }
        public List<MarketModel> Markets { get; set; }
        public List<LegModel> Legs { get; set; }
        public BetModel Bet { get; set; }
    }
}
