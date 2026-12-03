using System.Text;

static class Day02
{
    public static string Part1(string input)
    {
        var pattern = "roygbv";
        var result = 0;

        foreach (char character in input)
        {
            var nextPos = pattern.IndexOf(character);
            if (nextPos == 0) { result += 6; continue; }
            result += nextPos;
            pattern = pattern[nextPos..] + pattern[..nextPos];
        }

        return result.ToString();
    }

    public static string Part2(string input)
    {
        var counts = input.CountBy(i => i).ToDictionary();
        
        var compiledProgram = new StringBuilder();
        
        foreach (var character in "rvbgyo")
        {
            if (counts.ContainsKey(character)) compiledProgram.Append(character, counts[character]);
        }

        return Part1(compiledProgram.ToString());
    }

}
