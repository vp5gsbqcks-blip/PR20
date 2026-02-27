namespace LetSGoGame.Models
{
    public class Player : Character
    {
        public int HealAmount { get; set; } = 15;
        public int SpecialAttackMultiplier { get; set; } = 4;
        public bool HasSpecialAttack { get; set; } = true;

        public Player(string name = "Игрок")
        {
            Name = name;
            MaxHealth = 100;
            CurrentHealth = 100;
            MinDamage = 6;
            MaxDamage = 12;
        }

        public void UseSpecialAttack()
        {
            HasSpecialAttack = false;
        }

        public int GetSpecialAttackDamage()
        {
            return GetAttackDamage() * SpecialAttackMultiplier;
        }

        public string GetHealthText() => $"HP: {CurrentHealth} / {MaxHealth}";
        public double GetHealthProgress() => (double)CurrentHealth / MaxHealth;
    }
}