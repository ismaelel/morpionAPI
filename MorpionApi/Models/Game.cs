namespace MorpionApi.Models
{
    public class Game
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public char[] Board { get; set; } = new char[9] { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ' };
        public char Resultat { get; set; } = ' ';
    }
}
