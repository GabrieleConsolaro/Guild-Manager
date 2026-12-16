using GuildManager.HeroManager;
using GuildManager.QuestManager;

namespace GuildManager
{
    internal class Guild
    {
        public int Treasury { get; private set; } = 100;
        private readonly List<Hero> hiredHeroes = new List<Hero>();
        public IReadOnlyList<Hero> HiredHeroes => hiredHeroes.AsReadOnly();
        private readonly List<Quest> assignedQuests = new List<Quest> ();
        public IReadOnlyList<Quest> AssignedQuests => assignedQuests.AsReadOnly();

        private bool WithdrawMoney(int gold)
        {
            if (gold <= 0 || Treasury < gold)
            {
                return false;
            }

            Treasury = Treasury - gold;
            return true;
        }
        public bool DepositMoney(int gold)
        {
            if (gold < 0)
            {
                return false;
            }

            Treasury += gold;
            return true;
        }

        public bool HireHero(Hero hero)
        {
            bool isHired = false;

            isHired = WithdrawMoney(20);

            if (!isHired)
            {
                return isHired;
            }

            hiredHeroes.Add(hero);
            return isHired;
        }

        public bool AssignQuest(Quest quest, Hero hero)
        {
            if (!quest.AssignQuest(hero))
            {
                return false;
            }

            assignedQuests.Add(quest);
            return true;
        }

        public bool GuildCompleteQuest(List<Quest> quests)
        {
           
            if(assignedQuests.Count == 0)
            {
                return false;
            }

            foreach(Quest quest in quests)
            {
                int questIndex = assignedQuests.IndexOf(quest);
                int heroIndex = hiredHeroes.IndexOf(quest.AssignedHero);

                if (quest.DaysToCompletion != 0 || questIndex == -1 || heroIndex == -1)
                {
                    continue;
                }

                Dictionary<string, int> questReward = new Dictionary<string, int>();
                questReward = assignedQuests[questIndex].CompleteQuest();

                DepositMoney(questReward["Gold"]);

                if (hiredHeroes[heroIndex].IncrementXp(questReward["XP"]))
                {
                    Console.WriteLine($"  {hiredHeroes[heroIndex].Name} level uped!");
                }
                
                assignedQuests.RemoveAt(questIndex);
            }

            return true;
        }

        public void DisplayHeroes()
        {

            foreach (Hero hero in this.hiredHeroes)
            {
                DisplayHeroInfo(hero);
            }
        }

        public static void DisplayHeroInfo(Hero hero)
        {
            const int BARLENGHT = 20;
            Console.WriteLine($"  {hero.Name}  |  {hero.AdventurerClass}");

            int xpBar = hero.xpRequired > 0 ? (hero.Xp * BARLENGHT) / hero.xpRequired : 0;

            string bar = new string('░', BARLENGHT);

            bar = bar.Remove(0, xpBar);
            bar = bar.Insert(0, new string('█', xpBar));

            if (hero.Level == Hero.MAX_LEVEL)
            {
                Console.WriteLine($"  Level: {hero.Level}  [{bar}] MAX LEVEL");
            }
            else
            {
                Console.WriteLine($"  Level: {hero.Level}  [{bar}] {hero.Xp}/{hero.xpRequired}");
            }
        }
    }
}
