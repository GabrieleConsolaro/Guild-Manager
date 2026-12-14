using GuildManager.HeroManager;

namespace GuildManager.QuestManager
{
    internal class Quest
    {
        public string QuestID { get;}
        public string QuestName { get; private set; }
        public string QuestDescription { get; private set; }
        public int QuestReward { get; private set; }
        public Hero AssignedHero { get; private set; }
        public bool IsAssigned { get; private set; }
        public bool IsComplete { get; private set; }
        public int DaysToCompletion { get; private set; }

        public Quest(string questID, string questName, string questDescription, int reward, int days)
        {
            this.QuestID = questID;
            this.QuestName = questName;
            this.QuestDescription = questDescription;

            if(reward > 0)
            {
                this.QuestReward = reward;
            }
            else
            {
                this.QuestReward = 0;
            }

            this.AssignedHero = new Hero("", "");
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

        public int CompleteQuest()
        {
            if (IsAssigned && !IsComplete)
            {
                IsComplete = true;
                AssignedHero.IsOnQuest = false;
                IsAssigned = false;
                AssignedHero = new Hero("", "");
                return QuestReward;
            }

            return 0;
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
