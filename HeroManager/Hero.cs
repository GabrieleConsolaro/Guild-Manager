namespace GuildManager.HeroManager
{
    internal class Hero
    {
        public string Name { get; }
        public string AdventurerClass { get; }

        public bool IsOnQuest { get; set; }

        public Hero(string name, string adventurerClass)
        {
            this.Name = name;
            this.AdventurerClass = adventurerClass;
            this.IsOnQuest = false;
        }
    }
}
