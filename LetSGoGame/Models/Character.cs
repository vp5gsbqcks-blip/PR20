using System;

namespace LetSGoGame.Models
{
    public abstract class Character
    {
        protected Random random = new Random();

        public int CurrentHealth { get; set; }
        public int MaxHealth { get; set; }
        public string Name { get; set; }
        public int MinDamage { get; set; }
        public int MaxDamage { get; set; }

        public bool IsAlive => CurrentHealth > 0;

        public virtual int TakeDamage(int damage)
        {
            CurrentHealth -= damage;
            if (CurrentHealth < 0) CurrentHealth = 0;
            return CurrentHealth;
        }

        public virtual int Heal(int healAmount)
        {
            CurrentHealth += healAmount;
            if (CurrentHealth > MaxHealth) CurrentHealth = MaxHealth;
            return CurrentHealth;
        }

        public virtual int GetAttackDamage()
        {
            return random.Next(MinDamage, MaxDamage + 1);
        }
    }
}