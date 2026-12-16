using GuildManager.Menus;

namespace GuildManager.QuestManager
{
    internal class QuestBoard
    {
        public List<Quest> Quests { get; private set; } = new List<Quest>()
            {
                new Quest("001", "Escort the Caravan", "See a merchant and his caravan safely to their destination.", 30, 50, 2),
                new Quest("002", "Wolves in the Forest", "Drive off the wolf pack preying on travelers along the forest road.", 40, 20, 1),
                new Quest("003", "The Goblin Cave", "Clear the goblins from their hideout in the mountains.", 60, 50, 3)
            };


        public void SelectQuestToAssign(Guild guild)
        {
            int selected = 0;
            int selectedHero = 0;

            selected = Menu.ScrollMenu(Quests, selected, quest =>
                $"{quest.QuestName}  |  {quest.QuestReward["Gold"]} gold  |  {quest.QuestReward["XP"]} xp  |  {quest.DaysToCompletion}d" +
                $"{Environment.NewLine}    {quest.QuestDescription}");

            if(selected != -1)
            {
                Console.Clear();
                Console.WriteLine("=== CHOOSE A HERO FOR THE QUEST ===\n");
                selectedHero = Menu.ScrollMenu(guild.HiredHeroes, selectedHero, hero => $"{hero.Name}  |  {hero.AdventurerClass}");

                if (!guild.HiredHeroes[selectedHero].IsOnQuest)
                {
                    if (guild.AssignQuest(Quests[selected], guild.HiredHeroes[selectedHero]))
                    {
                        Console.WriteLine($"  {guild.HiredHeroes[selectedHero].Name} has set out on {Quests[selected].QuestName}.");
                        Quests.RemoveAt(selected);
                    }
                    else
                    {
                        Console.WriteLine("  A hero has already taken this quest.");
                    }
                }
                else
                {
                    Console.WriteLine("  This hero is already out on a quest.");
                }
            }
            else
            {
                Console.WriteLine("  The quest board is empty.");
            }
        }


    }
}
