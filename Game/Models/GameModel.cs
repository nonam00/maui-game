using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Models
{
    public class GameModel
    {
        private string _secretNumber = "";
        private readonly Random _random = new Random();
        
        public string SecretNumber => _secretNumber;
        public List<GuessResult> GuessHistory { get; private set; } = new List<GuessResult>();
        public bool IsGameWon { get; private set; }
        public bool IsGameOver { get; private set; }
        
        public void StartNewGame()
        {
            _secretNumber = GenerateSecretNumber();
            GuessHistory.Clear();
            IsGameWon = false;
            IsGameOver = false;
        }
        
        private string GenerateSecretNumber()
        {
            var digits = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
            var secret = new List<int>();
            
            // Первая цифра не может быть 0
            var firstDigit = digits[_random.Next(1, 10)];
            secret.Add(firstDigit);
            digits.Remove(firstDigit);
            
            // Остальные 3 цифры
            for (int i = 0; i < 3; i++)
            {
                var digit = digits[_random.Next(digits.Count)];
                secret.Add(digit);
                digits.Remove(digit);
            }
            
            return string.Join("", secret);
        }
        
        public GuessResult MakeGuess(string guess)
        {
            if (string.IsNullOrEmpty(guess) || guess.Length != 4 || !guess.All(char.IsDigit))
            {
                throw new ArgumentException("Введите 4-значное число");
            }
            
            if (guess.Distinct().Count() != 4)
            {
                throw new ArgumentException("Все цифры должны быть разными");
            }
            
            var bulls = 0;
            var cows = 0;
            
            for (int i = 0; i < 4; i++)
            {
                if (guess[i] == _secretNumber[i])
                {
                    bulls++;
                }
                else if (_secretNumber.Contains(guess[i]))
                {
                    cows++;
                }
            }
            
            var result = new GuessResult
            {
                Guess = guess,
                Bulls = bulls,
                Cows = cows,
                GuessNumber = GuessHistory.Count + 1
            };
            
            GuessHistory.Add(result);
            
            if (bulls == 4)
            {
                IsGameWon = true;
                IsGameOver = true;
            }
            
            return result;
        }
        
        public void EndGame()
        {
            IsGameOver = true;
        }
    }
    
    public class GuessResult
    {
        public string Guess { get; set; } = "";
        public int Bulls { get; set; }
        public int Cows { get; set; }
        public int GuessNumber { get; set; }
        
        public string ResultText => $"{Bulls}Б {Cows}К";
    }
}
