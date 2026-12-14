using GuildManager.HeroManager;
using GuildManager.Menus;
using GuildManager.QuestManager;

namespace GuildManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Guild guild = new();
            QuestBoard questBoard = new();
            HeroBoard heroesBoard = new();

            List<string> options = new List<string>()
            {
                "Recruit a hero",
                "Browse available recruits",
                "View the guild roster",
                "Check the treasury",
                "Visit the quest board",
                "Close the guild for the day",
                "Exit the game"
            };

            int selected = 0;
            bool exit = false;
            int day = 1;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("============== GUILD MANAGER ==============");
                Console.WriteLine($"  Day {day}  |  Treasury: {guild.Treasury} gold");
                Console.WriteLine();
                selected = Menu.ScrollMenu(options, selected, option => option);
                Console.Clear();
                switch (selected)
                {
                    case 0:
                        Console.WriteLine("=== RECRUITMENT ===\n");
                        MenuAction.RecruitHeroes(guild, heroesBoard);
                        break;

                    case 1:
                        Console.WriteLine("=== AVAILABLE RECRUITS ===\n");
                        MenuAction.DisplayHeroes(heroesBoard.Heroes);
                        break;

                    case 2:
                        Console.WriteLine("=== GUILD ROSTER ===\n");
                        MenuAction.DisplayHeroes(guild.HiredHeroes);
                        break;

                    case 3:
                        Console.WriteLine("=== TREASURY ===\n");
                        Console.WriteLine($"  {guild.Treasury} gold");
                        break;

                    case 4:
                        Console.WriteLine("=== QUEST BOARD ===\n");
                        MenuAction.AssignQuest(guild, questBoard);
                        break;

                    case 5:
                        day++;
                        Console.WriteLine($"=== DAY {day} - GUILD REPORT ===\n");
                        MenuAction.PassTheDay(guild);
                        break;

                    case 6:
                        exit = true;
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine();
                    Console.WriteLine("  Press any key to return to the guild hall.");
                    Console.ReadKey(true);
                }
            }
        }
    }
}
