// 389. Find the Difference
// https://leetcode.com/problems/find-the-difference/

var solution = new XorSolution();
var result = solution.FindTheDifference("abcd", "abcde");
Console.WriteLine(result);
result = solution.FindTheDifference("", "y");
Console.WriteLine(result);

//Time: O(n), Space: O(1)
public class FrequencyArraySolution
{
    public char FindTheDifference(string s, string t)
    {
        const char start = 'a';
        var chars = new int[26];

        foreach (var c in s)
            chars[c - start]++;

        foreach (var c in t)
        {
            chars[c - start]--;

            if (chars[c - start] < 0)
                return c;
        }

        return ' ';
    }
}

//Time: O(n), Space: O(1)
public class XorSolution
{
    public char FindTheDifference(string s, string t)
    {
        var xor = '\0';

        foreach (var c in s)
            xor ^= c;

        foreach (var c in t)
            xor ^= c;

        return xor;
    }
}

//Time: O(n²), Space: O(n)
public class FirstSolution
{
    public char FindTheDifference(string s, string t)
    {
        var chars = new List<char>(s);

        for (int i = 0; i < t.Length; i++)
        {
            if (chars.Remove(t[i]))
                continue;

            return t[i];
        }

        return ' ';
    }
}