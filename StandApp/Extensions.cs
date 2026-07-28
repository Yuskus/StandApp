namespace StandApp;

public static class Extensions
{
    public static T? GetRandom<T>(this IEnumerable<T> source) where T : class
    {
        var count = source.Count();
        if (count == 0) return null;
        if (count == 1) return source.First();

        return source.Skip(Random.Shared.Next(0, count)).First();
    }
}
