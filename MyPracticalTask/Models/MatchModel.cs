namespace MyPracticalTask.Models
{
    public class MatchModel
    {
        public string MatchId { get; set; }
        public string Country { get; set; }
        public string LeagueId { get; set; }
        public string LeagueName { get; set; }
        public string MatchName { get; set; }
        public DateTime KickOffUtc { get; set; } 
        public string MatchTime { get; set; }    
        public DateTime MatchDate { get; set; }  
        public string Team1Id { get; set; }
        public string Team1Name { get; set; }
        public string Team2Id { get; set; }
        public string Team2Name { get; set; }
        //public int MatchId { get; set; }
        //public string League { get; set; }
        //public string Team1 { get; set; }
        //public string Team2 { get; set; }
        //public DateTime MatchDate { get; set; }
        //public string LocalTime => MatchDate.ToLocalTime().ToString("HH:mm");
    }
}
