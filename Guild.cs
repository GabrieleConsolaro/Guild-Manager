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

                if (quest.DaysToCompletion != 0 || questIndex == -1)
                {
                    continue;
                }

                DepositMoney(assignedQuests[questIndex].CompleteQuest());
                assignedQuests.RemoveAt(questIndex);
            }

            return true;
        }
    }
}
