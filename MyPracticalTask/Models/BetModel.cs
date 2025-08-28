namespace MyPracticalTask.Models
{
    public class BetModel
    {
        public int MatchId { get; set; }
        public int Legs { get; set; }
        public string SelectionMarketId { get; set; }
        public List<object> BetBuilderSelections { get; set; } 
        public string TotalOdds { get; set; }
        public int Pot1count { get; set; }
        public int Pot2count { get; set; }
        public int Pot3count { get; set; }
        public int Pot4count { get; set; }
        public int Pot5count { get; set; }

    }
}
