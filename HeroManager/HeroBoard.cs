using GuildManager.Menus;

namespace GuildManager.HeroManager
{
    internal class HeroBoard
    {
        public List<Hero> Heroes { get; private set; } = new List<Hero>()
            {
                new Hero("Ragnar", "Warrior", 1),
                new Hero("Merlin", "Wizard",  1),
                new Hero("Franco", "Archer",  10)
            };
        public void SelectHeroToRecruit(Guild guild)
        {
            int selected = 0;
            selected = Menu.ScrollMenu(Heroes, selected, hero => $"  {hero.Name}  |  {hero.AdventurerClass}  |  Level: {hero.Level}");

            if (selected != -1)
            {
                // HireHero returns false if the guild cannot afford the recruitment fee.
                if (guild.HireHero(Heroes[selected]))
                {
                    Console.WriteLine($"  {Heroes[selected].Name} has joined the guild.");
                    Heroes.RemoveAt(selected);
                }
                else
                {
                    Console.WriteLine("  The guild treasury can't cover the recruitment fee.");
                }
            }
            else
            {
                Console.WriteLine("  No recruits are waiting to join the guild.");
            }
        }

        public static void DisplayHeroInfo(Hero hero)
        {
            Console.WriteLine($"  {hero.Name}  |  {hero.AdventurerClass}  |  Level: {hero.Level}");
        }

        public static void DisplayHeroes(IReadOnlyList<Hero> heros)
        {

            foreach (Hero hero in heros)
            {
                DisplayHeroInfo(hero);
            }
        }
    }
}
