namespace GuildManager.HeroManager
{
    internal class Hero
    {
        private const int BASE_XP = 100;
        private const int XP_INCREMENT = 50;
        public const int MAX_LEVEL = 10;

        public string Name { get; }
        public string AdventurerClass { get; }

        public bool IsOnQuest { get; set; }

        public int Level { get; private set; }
        public int Xp { get; private set; }
        public int xpRequired { get; private set; } = 0;

        public Hero(string name, string adventurerClass, int level)
        {
            this.Name = name;
            this.AdventurerClass = adventurerClass;
            this.IsOnQuest = false;

            this.Level= level switch
            {
                <= 0 => 1,
                > MAX_LEVEL => MAX_LEVEL,
                _ => level
            };

            this.Xp = 0;
            this.xpRequired = GetRequiredXp();
        }

        private int GetRequiredXp()
        {
            if(Level >= MAX_LEVEL)
            {
                return 0;
            }

            return BASE_XP + (Level - 1) * XP_INCREMENT;
        }

        public bool IncrementXp(int gainedXp)
        {
            if(gainedXp <= 0)
            {
                return false;
            }

            Xp += gainedXp;

            if(xpRequired == 0)
            {
                Xp = 0;
                return false;
            }

            if(Xp >= xpRequired)
            {
                LevelUp();
                return true;
            }

            return false;
        }

        private void LevelUp()
        {
            Level++;
            Xp = 0;
            xpRequired = GetRequiredXp();
        }
    }
}
