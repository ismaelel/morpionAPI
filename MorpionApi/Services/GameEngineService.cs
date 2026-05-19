using MorpionApi.Models;

namespace MorpionApi.Services
{
    public class GameEngineService
    {

        private Game? _currentGame;
        private readonly Random _random = new();

        public Game CreateGame()
        {
            _currentGame = new Game();
            return _currentGame;
        }

        public Game? GetCurrentGame()
        {
            return _currentGame;
        }

        public Game? PlayMove(int position)
        {
            if (_currentGame == null || _currentGame.Resultat != ' ') return null;

            // TOUR DE L'HUMAIN ('X')
            if (position < 0 || position > 8 || _currentGame.Board[position] != ' ') return _currentGame;

            _currentGame.Board[position] = 'X';
            _currentGame.Resultat = VerifierFinDePartie(_currentGame.Board);

            // TOUR DU BOT ('O')
            if (_currentGame.Resultat == ' ')
            {
                int botMove = GetBotMove(_currentGame.Board);
                if (botMove != -1)
                {
                    _currentGame.Board[botMove] = 'O';
                    _currentGame.Resultat = VerifierFinDePartie(_currentGame.Board);
                }
            }

            return _currentGame;
        }

        private int GetBotMove(char[] board)
        {
            var emptySpots = new List<int>();
            for (int i = 0; i < board.Length; i++)
            {
                if (board[i] == ' ') emptySpots.Add(i);
            }
            if (emptySpots.Count == 0) return -1;
            return emptySpots[_random.Next(emptySpots.Count)];
        }

        private char VerifierFinDePartie(char[] b)
        {
            int[,] winConditions = new int[,] {
                {0, 1, 2}, {3, 4, 5}, {6, 7, 8},
                {0, 3, 6}, {1, 4, 7}, {2, 5, 8},
                {0, 4, 8}, {2, 4, 6}
            };

            for (int i = 0; i < 8; i++)
            {
                if (b[winConditions[i, 0]] != ' ' &&
                    b[winConditions[i, 0]] == b[winConditions[i, 1]] &&
                    b[winConditions[i, 1]] == b[winConditions[i, 2]])
                {
                    return b[winConditions[i, 0]];
                }
            }
            if (!b.Contains(' ')) return 'N';
            return ' ';
        }
    }
}