using MorpionApi.Models;
using System.Collections.Concurrent;

namespace MorpionApi.Services
{
    public class GameEngineService
    {
        private readonly ConcurrentDictionary<string, Game> _activeGames = new();
        private readonly Random _random = new();

        public Game CreateGame(string userId)
        {
            var newGame = new Game();
            _activeGames[userId] = newGame;
            return newGame;
        }

        public Game? GetCurrentGame(string userId)
        {
            _activeGames.TryGetValue(userId, out var game);
            return game;
        }

        public Game? PlayMove(string userId, int position)
        {
            if (!_activeGames.TryGetValue(userId, out var game) || game.Resultat != ' ') return null;

            // TOUR DE L'HUMAIN ('X')
            if (position < 0 || position > 8 || game.Board[position] != ' ') return game;

            game.Board[position] = 'X';
            game.Resultat = VerifierFinDePartie(game.Board);

            // TOUR DU BOT ('O')
            if (game.Resultat == ' ')
            {
                int botMove = GetBotMove(game.Board);
                if (botMove != -1)
                {
                    game.Board[botMove] = 'O';
                    game.Resultat = VerifierFinDePartie(game.Board);
                }
            }

            return game;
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