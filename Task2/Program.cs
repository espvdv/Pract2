using System;

class Player
{
    public event Action<int, int>? DamageTaken;

    public int HP { get; private set; }

    public Player(int hp)
    {
        HP = hp;
    }

    public void TakeDamage(int damage)
    {
        HP -= damage;
        if (HP < 0) HP = 0;

        DamageTaken?.Invoke(damage, HP);
    }
}

class UIHealthBar
{
    public void Subscribe(Player player)
    {
        player.DamageTaken += ShowHP;
    }

    private void ShowHP(int damage, int currentHP)
    {
        Console.WriteLine($"UIHealthBar: Current HP = {currentHP}");
    }
}

class SoundSystem
{
    public void Subscribe(Player player)
    {
        player.DamageTaken += PlaySound;
    }

    private void PlaySound(int damage, int currentHP)
    {
        Console.WriteLine("SoundSystem: Damage sound played");

        if (currentHP <= 20 && currentHP > 0)
            Console.WriteLine("SoundSystem: Critical health sound played");
    }
}

class AchievementSystem
{
    private bool halfHealthUnlocked = false;
    private bool deathUnlocked = false;

    public void Subscribe(Player player)
    {
        player.DamageTaken += CheckAchievements;
    }

    private void CheckAchievements(int damage, int currentHP)
    {
        if (currentHP <= 50 && !halfHealthUnlocked)
        {
            Console.WriteLine("Achievement unlocked: Half Health");
            halfHealthUnlocked = true;
        }

        if (currentHP <= 0 && !deathUnlocked)
        {
            Console.WriteLine("Achievement unlocked: First Death");
            deathUnlocked = true;
        }
    }
}

class GameLogger
{
    public void Subscribe(Player player)
    {
        player.DamageTaken += Log;
    }

    private void Log(int damage, int currentHP)
    {
        Console.WriteLine($"GameLogger: Player took {damage} damage, HP now {currentHP}");
    }
}

class Program
{
    static void Main()
    {
        var player = new Player(100);

        var ui = new UIHealthBar();
        var sound = new SoundSystem();
        var achievements = new AchievementSystem();
        var logger = new GameLogger();

        ui.Subscribe(player);
        sound.Subscribe(player);
        achievements.Subscribe(player);
        logger.Subscribe(player);

        player.TakeDamage(20);
        player.TakeDamage(35);
        player.TakeDamage(30);
        player.TakeDamage(20);
    }
}