static class Day01
{
    public static string Part1(string[] input)
    {
        var count = input.CountBy(input => input);

        count = count.OrderByDescending(count => count.Value).Take(3);

        foreach (var item in count)
        {
            Console.WriteLine($"{item.Key}: {item.Value}");
        }

        var result = 0;

        foreach (var item in count)
        {
            Console.WriteLine($"{int.Parse(item.Key)}");
            if (result == 0)
            {
                result = int.Parse(item.Key);
                continue;
            }
            result *= int.Parse(item.Key);
        }

        return result.ToString();
    }
}