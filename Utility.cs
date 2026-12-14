namespace GuildManager
{
    internal class Utility
    {
        public static int ListCount<T>(IReadOnlyList<T> list)
        {
            return list.Count;
        }
    }
}
