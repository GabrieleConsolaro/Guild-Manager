using GuildManager.HeroManager;

namespace GuildManager.QuestManager
{
    internal class Quest
    {
        public string QuestID { get;}
        public string QuestName { get; private set; }
        public string QuestDescription { get; private set; }
        public Dictionary<string, int> QuestReward { get; private set; } = new();
        public Hero AssignedHero { get; private set; }
        public bool IsAssigned { get; private set; }
        public bool IsComplete { get; private set; }
        public int DaysToCompletion { get; private set; }

        public Quest(string questID, string questName, string questDescription, int goldReward, int xpReward, int days)
        {
            this.QuestID = questID;
            this.QuestName = questName;
            this.QuestDescription = questDescription;

            this.QuestReward.Add("Gold", 0);
            this.QuestReward.Add("XP", 0);

            QuestReward["Gold"] = goldReward switch
            {
                > 0 => goldReward,
                _ => 0
            };

            QuestReward["XP"] = xpReward switch
            {
                > 0 => xpReward,
                _ => 0
            };

            this.AssignedHero = new Hero("", "", 0);
            this.IsAssigned = false;
            this.IsComplete = false;
            this.DaysToCompletion = days;
        }

        public bool AssignQuest(Hero hero)
        {
            if (IsAssigned || hero.IsOnQuest)
            {
                return false;
            }

            AssignedHero = hero;
            AssignedHero.IsOnQuest = true;
            IsAssigned = true;
            return true;
        }

        public Dictionary<string,int> CompleteQuest()
        {
            if (IsAssigned && !IsComplete)
            {
                IsComplete = true;
                AssignedHero.IsOnQuest = false;
                IsAssigned = false;
                AssignedHero = new Hero("", "", 0);
                return QuestReward;
            }

            return new Dictionary<string,int>();
        }

        public bool PassTheDay()
        {
            DaysToCompletion -= 1;

            if(DaysToCompletion <= 0)
            {
                DaysToCompletion = 0;
                return true;
            }

            return false;
        }
    }
}
