using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using LetSGoGame.Models;

namespace LetSGoGame.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private GameManager _gameManager;

        public GameManager GameManager
        {
            get => _gameManager;
            set => SetProperty(ref _gameManager, value);
        }

        public string PlayerHealth => GameManager?.Player?.GetHealthText() ?? "HP: 100 / 100";
        public string MonsterHealth => GameManager?.Monster?.GetHealthText() ?? "HP: 80 / 80";
        public double PlayerHealthProgress => GameManager?.Player?.GetHealthProgress() ?? 1.0;
        public double MonsterHealthProgress => GameManager?.Monster?.GetHealthProgress() ?? 1.0;
        public string GameStatus => GameManager?.IsGameActive == true ? "Бой продолжается" : "Игра окончена";
        public bool IsGameActive => GameManager?.IsGameActive ?? false;
        public string SpecialAttackStatus => GameManager?.Player?.HasSpecialAttack == true
            ? "Супер-атака доступна"
            : "Супер-атака использована";
        public bool CanUseSpecialAttack => (GameManager?.Player?.HasSpecialAttack ?? false) && IsGameActive;

        public ICommand AttackCommand { get; }
        public ICommand SpecialAttackCommand { get; }
        public ICommand HealCommand { get; }
        public ICommand SurrenderCommand { get; }
        public ICommand NewGameCommand { get; }
        public ICommand SetNamesCommand { get; }

        public MainViewModel()
        {
            GameManager = new GameManager();

            AttackCommand = new Command(ExecuteAttack);
            SpecialAttackCommand = new Command(ExecuteSpecialAttack);
            HealCommand = new Command(ExecuteHeal);
            SurrenderCommand = new Command(ExecuteSurrender);
            NewGameCommand = new Command(ExecuteNewGame);
            GameManager.PropertyChanged += (sender, args) =>
            {
                OnAllPropertiesChanged();
            };
        }

        private void ExecuteAttack()
        {
            GameManager.PlayerAttack();
            OnAllPropertiesChanged();
        }

        private void ExecuteSpecialAttack()
        {
            GameManager.PlayerSpecialAttack();
            OnAllPropertiesChanged();
        }

        private void ExecuteHeal()
        {
            GameManager.PlayerHeal();
            OnAllPropertiesChanged();
        }

        private void ExecuteSurrender()
        {
            GameManager.PlayerSurrender();
            OnAllPropertiesChanged();
        }

        private void ExecuteNewGame()
        {
            GameManager.InitializeGame();
            OnAllPropertiesChanged();
        }

       

        private void OnAllPropertiesChanged()
        {
            OnPropertyChanged(nameof(PlayerHealth));
            OnPropertyChanged(nameof(MonsterHealth));
            OnPropertyChanged(nameof(PlayerHealthProgress));
            OnPropertyChanged(nameof(MonsterHealthProgress));
            OnPropertyChanged(nameof(GameStatus));
            OnPropertyChanged(nameof(IsGameActive));
            OnPropertyChanged(nameof(SpecialAttackStatus));
            OnPropertyChanged(nameof(CanUseSpecialAttack));
        }

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T backingStore, T value,
            [CallerMemberName] string propertyName = "",
            Action onChanged = null)
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            onChanged?.Invoke();
            OnPropertyChanged(propertyName);
            return true;
        }
        #endregion
    }
}