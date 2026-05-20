namespace MorpionApi.Models
{
    public class GameRecord
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public char Resultat { get; set; }
        public DateTime DatePartie { get; set; } = DateTime.UtcNow;
    }
}