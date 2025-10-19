using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Game.Models;

namespace Game.ViewModels
{
    public class GameViewModel : INotifyPropertyChanged
    {
        private readonly GameModel _gameModel;
        private readonly IDispatcher _dispatcher;
        
        private string _currentGuess = "";
        private string _statusMessage = "Введите 4-значное число с разными цифрами";
        private bool _isGameActive = false;
        private TimeSpan _timeLimit = TimeSpan.FromMinutes(5);
        private TimeSpan _remainingTime;
        private double _progressValue = 100;
        private bool _isTimerRunning = false;
        
        public ObservableCollection<GuessResult> GuessHistory { get; } = new ObservableCollection<GuessResult>();
        
        public string CurrentGuess
        {
            get => _currentGuess;
            set
            {
                if (_currentGuess != value)
                {
                    _currentGuess = value;
                    OnPropertyChanged();
                }
            }
        }
        
        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                if (_statusMessage != value)
                {
                    _statusMessage = value;
                    OnPropertyChanged();
                }
            }
        }
        
        public bool IsGameActive
        {
            get => _isGameActive;
            set
            {
                if (_isGameActive != value)
                {
                    _isGameActive = value;
                    OnPropertyChanged();
                }
            }
        }
        
        public TimeSpan TimeLimit
        {
            get => _timeLimit;
            set
            {
                if (_timeLimit != value)
                {
                    _timeLimit = value;
                    OnPropertyChanged();
                    RemainingTime = value;
                }
            }
        }
        
        public TimeSpan RemainingTime
        {
            get => _remainingTime;
            set
            {
                if (_remainingTime != value)
                {
                    _remainingTime = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TimeDisplay));
                    UpdateProgress();
                }
            }
        }
        
        public double ProgressValue
        {
            get => _progressValue;
            set
            {
                if (_progressValue != value)
                {
                    _progressValue = value;
                    OnPropertyChanged();
                }
            }
        }
        
        public string TimeDisplay => RemainingTime.ToString(@"mm\:ss");
        
        public ICommand StartGameCommand { get; }
        public ICommand MakeGuessCommand { get; }
        public ICommand NewGameCommand { get; }
        public ICommand SetTimeLimitCommand { get; }
        
        public GameViewModel()
        {
            _gameModel = new GameModel();
            _dispatcher = Application.Current?.Dispatcher ?? throw new InvalidOperationException("Dispatcher not available");
            
            StartGameCommand = new Command(StartGame);
            MakeGuessCommand = new Command<string>(MakeGuess, CanMakeGuess);
            NewGameCommand = new Command(NewGame);
            SetTimeLimitCommand = new Command<string>(SetTimeLimitFromString);
            
            RemainingTime = TimeLimit;
        }
        
        private void StartGame()
        {
            _gameModel.StartNewGame();
            GuessHistory.Clear();
            CurrentGuess = "";
            IsGameActive = true;
            StatusMessage = "Игра началась! Введите ваше предположение.";
            RemainingTime = TimeLimit;
            StartTimer();
        }
        
        private void NewGame()
        {
            StopTimer();
            _gameModel.StartNewGame();
            GuessHistory.Clear();
            CurrentGuess = "";
            IsGameActive = false;
            StatusMessage = "Введите 4-значное число с разными цифрами";
            RemainingTime = TimeLimit;
            ProgressValue = 100;
        }
        
        private bool CanMakeGuess(string guess)
        {
            return IsGameActive && !string.IsNullOrEmpty(guess) && guess.Length == 4;
        }
        
        private void MakeGuess(string guess)
        {
            if (!IsGameActive || _gameModel.IsGameOver)
                return;
                
            try
            {
                var result = _gameModel.MakeGuess(guess);
                GuessHistory.Add(result);
                
                if (_gameModel.IsGameWon)
                {
                    StopTimer();
                    StatusMessage = $"Поздравляем! Вы угадали число за {result.GuessNumber} попыток!";
                    IsGameActive = false;
                }
                else
                {
                    StatusMessage = $"Попытка {result.GuessNumber}: {result.ResultText}. Попробуйте еще раз.";
                }
                
                CurrentGuess = "";
            }
            catch (ArgumentException ex)
            {
                StatusMessage = ex.Message;
            }
        }
        
        private void StartTimer()
        {
            if (_isTimerRunning)
                return;
                
            _isTimerRunning = true;
            Task.Run(async () =>
            {
                while (_isTimerRunning && RemainingTime > TimeSpan.Zero && IsGameActive)
                {
                    await Task.Delay(1000);
                    
                    if (_isTimerRunning)
                    {
                        _dispatcher.Dispatch(() =>
                        {
                            RemainingTime = RemainingTime.Subtract(TimeSpan.FromSeconds(1));
                        });
                    }
                }
                
                if (_isTimerRunning && RemainingTime <= TimeSpan.Zero && IsGameActive)
                {
                    _dispatcher.Dispatch(() =>
                    {
                        StopTimer();
                        _gameModel.EndGame();
                        IsGameActive = false;
                        StatusMessage = $"Время вышло! Загаданное число было: {_gameModel.SecretNumber}";
                    });
                }
            });
        }
        
        private void StopTimer()
        {
            _isTimerRunning = false;
        }
        
        private void SetTimeLimitFromString(string? timeParameter)
        {
            if (IsGameActive)
                return;

            if (!string.IsNullOrWhiteSpace(timeParameter) && TimeSpan.TryParse(timeParameter, out var parsed))
            {
                TimeLimit = parsed;
                StatusMessage = $"Время на игру установлено: {parsed.TotalMinutes} минут";
            }
        }
        
        private void UpdateProgress()
        {
            if (TimeLimit.TotalSeconds > 0)
            {
                ProgressValue = (RemainingTime.TotalSeconds / TimeLimit.TotalSeconds) * 100;
            }
        }
        
        public event PropertyChangedEventHandler? PropertyChanged;
        
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
