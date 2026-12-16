using GuildManager.HeroManager;
using GuildManager.QuestManager;

namespace GuildManager.Menus
{
    internal static class MenuAction
    {
        public static void RecruitHeroes(Guild guild, HeroBoard heroesboard)
        {
            if (Utility.ListCount(heroesboard.Heroes) == 0)
            {
                Console.WriteLine("  No recruits are waiting to join the guild.");
                return;
            }

            heroesboard.SelectHeroToRecruit(guild);
        }

        public static void AssignQuest(Guild guild, QuestBoard questBoard)
        {
            if (Utility.ListCount(guild.HiredHeroes) == 0)
            {
                Console.WriteLine("  Recruit a hero before taking on a quest.");
                return;
            }
            questBoard.SelectQuestToAssign(guild);
        }

        public static void DisplayHeroes(IReadOnlyList<Hero> heroes)
        {
            if (Utility.ListCount(heroes) == 0)
            {
                Console.WriteLine("  No heroes on this list.");
                return;
            }
            HeroBoard.DisplayHeroes(heroes);
        }

        public static void DisplayHeroes(Guild guild)
        {
            if (Utility.ListCount(guild.HiredHeroes) == 0)
            {
                Console.WriteLine("  No heroes on this list.");
                return;
            }
            guild.DisplayHeroes();
        }

        public static void PassTheDay(Guild guild)
        {
            if(guild.AssignedQuests.Count == 0)
            {
                return;
            }

            List<Quest> quests = new List<Quest>();
            foreach(Quest quest in guild.AssignedQuests)
            {
                if (quest.PassTheDay())
                {
                    quests.Add(quest);
                }
            }

            guild.GuildCompleteQuest(quests);

            foreach (Quest quest in quests)
            {
                Console.WriteLine($"  Quest complete: {quest.QuestName}. The guild earned {quest.QuestReward["Gold"]} gold.");
            }
        }


    }
}
