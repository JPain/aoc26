static class Day01
{
    public static string Part1(string[] input)
    {
        return GetResultOfthing(input, true);
    }

    public static string Part2(string[] input)
    {
        return GetResultOfthing(input, false);
    }

    // Direction: true is most occurances. false is least occurances.
    private static string GetResultOfthing(string[] input, bool direction)
    {
        var count = input.CountBy(input => input);

        count = direction ? count.OrderByDescending(count => count.Value) : count.OrderBy(count => count.Value);

        var countArray = count.Take(3).ToArray();

        var result = int.Parse(countArray[0].Key) * int.Parse(countArray[1].Key) * int.Parse(countArray[2].Key);

        return result.ToString();
    }
}