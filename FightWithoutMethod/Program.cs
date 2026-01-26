int heroHp = 100;
int heroStamina = 100;
Console.WriteLine("Hur många fiender vill du slåss mot? (1-10)");

int numEnemies = GetNumberOfEnemies();

for (int i = 0; i < numEnemies; i++)
{
  int enemyHp = 100;
  int round = 1;
  while (heroHp > 0 && enemyHp > 0)
  {
    DisplayInfo(heroHp, heroStamina, i, enemyHp, round);

    if (heroStamina <= 0)
    {
      Console.WriteLine("Du är alldeles för trött den här rundan; du måste vila.");
      heroStamina = 100;
    }
    else
    {
      Console.WriteLine("Hur många gånger vill du attackera? (1-5)");

      int numAttacks = GetNumberOfAttacks();

      for (int j = 0; j < numAttacks; j++)
      {
        int heroDamage = Random.Shared.Next(10, 20);
        int staminaCost = Random.Shared.Next(30, 45);
        enemyHp -= heroDamage;
        heroStamina -= staminaCost;
        Console.WriteLine($" Du anfaller fiende {i + 1} och gör \x1b[91m{heroDamage}\x1b[0m i skada.");
        Console.WriteLine($" Det kostar {staminaCost} stamina.");
        if (heroStamina <= 0)
        {
          Console.WriteLine("Du har slut på stamina!");
          break;
        }
      }
    }

    Console.WriteLine("--------------------");

    heroHp = EnemyTurn(heroHp, i);

    if (heroHp > 0 && enemyHp > 0)
    {
      Console.WriteLine("Tryck på Enter för nästa runda");
      Console.ReadLine();
    }

    heroHp = Math.Max(heroHp, 0);
    heroStamina = Math.Max(heroStamina, 0);
    enemyHp = Math.Max(enemyHp, 0);
  }

  if (heroHp <= 0)
  {
    Console.WriteLine("Du dog! Spelet är slut!");
    break;
  }
}

if (heroHp > 0)
{
  Console.WriteLine("Du vann mot alla! Spelet är slut!");
}

Console.WriteLine("Tryck på Enter för att avsluta");
Console.ReadLine();


// ---

static int GetNumberOfEnemies()
{
  int numEnemies = 0;
  while (true)
  {
    string tmp = Console.ReadLine();
    bool success = int.TryParse(tmp, out numEnemies);
    if (!success)
    {
      Console.WriteLine("Du måste skriva ett tal!");
    }
    else if (numEnemies <= 0 || numEnemies > 10)
    {
      Console.WriteLine("Du får skriva minst 1 och max 10!");
    }
    else
    {
      break;
    }
  }

  return numEnemies;
}

static int GetNumberOfAttacks()
{
  int numAttacks = 0;
  while (true)
  {
    string tmp = Console.ReadLine();
    bool success = int.TryParse(tmp, out numAttacks);
    if (!success)
    {
      Console.WriteLine("Du måste skriva ett tal!");
    }
    else if (numAttacks <= 0 || numAttacks > 5)
    {
      Console.WriteLine("Du får skriva minst 1 och max 5!");
    }
    else
    {
      break;
    }
  }
  return numAttacks;
}

static void DisplayInfo(int heroHp, int heroStamina, int i, int enemyHp, int round)
{
  Console.Clear();
  Console.WriteLine("====================");
  Console.WriteLine($"Runda {round} mot fiende {i + 1}");
  Console.WriteLine($" HJÄLTE: hp [\x1b[32m{heroHp}\x1b[0m] stamina [\x1b[94m{heroStamina}\x1b[0m]");
  Console.WriteLine($" FIENDE {i + 1}: hp [\x1b[32m{enemyHp}\x1b[0m]");
  Console.WriteLine("-- Tryck Enter för att köra rundan-- ");
  Console.ReadLine();
}

static int EnemyTurn(int heroHp, int enemyNum)
{
  int enemyDamage = Random.Shared.Next(10, 20);
  heroHp -= enemyDamage;
  Console.WriteLine($" Fiende {enemyNum + 1} anfaller dig och gör \x1b[91m{enemyDamage}\x1b[0m i skada");
  return heroHp;
}