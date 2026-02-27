namespace LetSGoGame.Models
{
    public class Monster : Character
    {
        public Monster(string name = "Монстр")
        {
            Name = name;
            MaxHealth = 80;
            CurrentHealth = 80;
            MinDamage = 5;
            MaxDamage = 10;
        }

        public string GetHealthText() => $"HP: {CurrentHealth} / {MaxHealth}";
        public double GetHealthProgress() => (double)CurrentHealth / MaxHealth;
    }
}