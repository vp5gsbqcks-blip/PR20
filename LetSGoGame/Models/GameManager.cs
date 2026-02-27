using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace LetSGoGame.Models
{
    public class GameManager : INotifyPropertyChanged
    {
        private Monster _monster;
        private Player _player;
        private string _gameLog;
        private int _turnCount = 0;
        private bool _isGameActive = true;
        private Random _random = new Random();

        public Monster Monster
        {
            get => _monster;
            set => SetProperty(ref _monster, value);
        }

        public Player Player
        {
            get => _player;
            set => SetProperty(ref _player, value);
        }

        public string GameLog
        {
            get => _gameLog;
            set => SetProperty(ref _gameLog, value);
        }

        public int TurnCount
        {
            get => _turnCount;
            set => SetProperty(ref _turnCount, value);
        }

        public bool IsGameActive
        {
            get => _isGameActive;
            set => SetProperty(ref _isGameActive, value);
        }

        public ObservableCollection<string> BattleLog { get; } = new ObservableCollection<string>();

        public GameManager()
        {
            InitializeGame();
        }

        public void InitializeGame()
        {
            Player = new Player();
            Monster = new Monster();
            GameLog = "Бой начат...";
            BattleLog.Clear();
            BattleLog.Add("Бой начат!");
            TurnCount = 0;
            IsGameActive = true;
            AddToLog("Новая игра начата!");
        }

        public void PlayerAttack()
        {
            if (!IsGameActive) return;

            TurnCount++;
            int damage = Player.GetAttackDamage();
            Monster.TakeDamage(damage);
            AddToLog($"{TurnCount}| {Player.Name} нанёс {damage} урона!");

            if (CheckGameOver()) return;

            MonsterTurn();
        }

        public void PlayerSpecialAttack()
        {
            if (!IsGameActive || !Player.HasSpecialAttack) return;

            TurnCount++;
            int damage = Player.GetSpecialAttackDamage();
            Monster.TakeDamage(damage);
            Player.UseSpecialAttack();
            AddToLog($"{TurnCount}| {Player.Name} использовал супер-атаку и нанёс {damage} урона!");

            if (CheckGameOver()) return;

            MonsterTurn();
        }

        public void PlayerHeal()
        {
            if (!IsGameActive) return;

            TurnCount++;
            int healAmount = Player.HealAmount;
            Player.Heal(healAmount);
            AddToLog($"{TurnCount}| {Player.Name} восстановил {healAmount} HP!");

            MonsterTurn();
        }

        public void PlayerSurrender()
        {
            TurnCount++;
            AddToLog($"{TurnCount}| {Player.Name} сдался!");
            GameOver("Монстр победил!");
        }

        private void MonsterTurn()
        {
            if (!IsGameActive) return;

            TurnCount++;
            int damage = Monster.GetAttackDamage();
            Player.TakeDamage(damage);
            AddToLog($"{TurnCount}| {Monster.Name} нанёс {damage} урона!");

            CheckGameOver();
        }

        private bool CheckGameOver()
        {
            if (!Player.IsAlive)
            {
                GameOver($"{Monster.Name} победил!");
                return true;
            }

            if (!Monster.IsAlive)
            {
                GameOver($"{Player.Name} победил!");
                return true;
            }

            return false;
        }

        private void GameOver(string message)
        {
            IsGameActive = false;
            AddToLog($"Игра окончена! {message}");
            BattleLog.Add($"=== Игра окончена ===");
            BattleLog.Add($"{message}");
            BattleLog.Add($"Всего ходов: {TurnCount}");
        }

        private void AddToLog(string message)
        {
            BattleLog.Add(message);
            GameLog = string.Join("\n", BattleLog);
        }

        public void SetNames(string playerName, string monsterName)
        {
            if (!string.IsNullOrWhiteSpace(playerName))
                Player.Name = playerName;

            if (!string.IsNullOrWhiteSpace(monsterName))
                Monster.Name = monsterName;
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