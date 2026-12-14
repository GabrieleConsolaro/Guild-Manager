namespace GuildManager.Menus
{
    internal static class Menu
    {
        /// <summary>
        /// Displays an interactive console menu that allows the user
        /// to navigate through a list of options and select an item.
        /// </summary>
        /// <typeparam name="T">
        /// The type of the items contained in the options list.
        /// </typeparam>
        /// <param name="options">
        /// The list of available options to display in the menu.
        /// </param>
        /// <param name="selected">
        /// The index of the initially selected option.
        /// </param>
        /// <param name="display">
        /// A function that takes an item of type T and returns a string
        /// representing how that item should be displayed in the menu.
        /// This function is passed as a parameter and called for each option,
        /// allowing the caller to customize how items are shown.
        /// </param>
        /// <returns>
        /// The index of the selected option when Enter is pressed,
        /// or -1 if the options list is empty.
        /// </returns>
        public static int ScrollMenu<T>(IReadOnlyList<T> options, int selected, Func<T, string> display)
        {
            int optionsCount = options.Count;

            if (optionsCount == 0)
            {
                return -1;
            }

            // Ensure the initial selection is within the valid index range.
            selected = Math.Clamp(selected, 0, optionsCount - 1);

            int[] optionRows = new int[optionsCount];

            for (int i = 0; i < optionsCount; i++)
            {
                optionRows[i] = Console.CursorTop;
                char marker = selected == i ? '>' : ' ';
                Console.WriteLine($"{marker}   {display(options[i])}");
            }

            Console.WriteLine();
            Console.WriteLine("  Arrows / W / S    Enter to select");
            int menuEndRow = Console.CursorTop;

            while (true)
            {
                ConsoleKey key = Console.ReadKey(intercept: true).Key;
                if (key == ConsoleKey.Enter)
                {
                    return selected;
                }

                int next = key switch
                {
                    ConsoleKey.W or ConsoleKey.UpArrow => Math.Max(0, selected - 1),
                    ConsoleKey.S or ConsoleKey.DownArrow => Math.Min(optionsCount - 1, selected + 1),
                    _ => selected
                };

                if (next != selected)
                {
                    Console.SetCursorPosition(0, optionRows[selected]);
                    Console.Write(' ');
                    Console.SetCursorPosition(0, optionRows[next]);
                    Console.Write('>');
                    Console.SetCursorPosition(0, menuEndRow);
                    selected = next;
                }
            }
        }
    }
}
