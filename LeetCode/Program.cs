//242. Valid Anagram
//https://leetcode.com/problems/valid-anagram/
//Given two strings s and t, return true if t is an anagram of s, and false otherwise.

var solution = new FrequencyArraySolution();
var result = false;
result = solution.IsAnagram("anagram", "nagaram");
Console.WriteLine(result);
result = solution.IsAnagram("rat", "car");
Console.WriteLine(result);

// Time: O(n log n) // Space: O(n)
public class SortingSolution
{
    public bool IsAnagram(string s, string t)
    {
        if (s.Length != t.Length)
            return false;

        var sChars = s.ToCharArray();
        var tChars = t.ToCharArray();

        Array.Sort(sChars);
        Array.Sort(tChars);

        for (int i = 0; i < sChars.Length; i++)
        {
            if (sChars[i] != tChars[i])
                return false;
        }

        return true;
    }
}

// Time: O(n) // Space: O(k), where k is the number of unique characters
public class DictionarySolution
{
    public bool IsAnagram(string s, string t)
    {
        if (s.Length != t.Length)
            return false;

        var charCount = new Dictionary<char, int>();

        foreach (var c in s)
        {
            if (!charCount.TryAdd(c, 1))
                charCount[c]++;
        }

        foreach (var c in t)
        {
            if (!charCount.TryGetValue(c, out var value))
                return false;

            charCount[c] = --value;

            if (value < 0)
                return false;
        }

        return true;
    }
}

//Time: O(n) // Space: O(1)
//Coincides with my decision
public class FrequencyArraySolution
{
    public bool IsAnagram(string s, string t)
    {
        if (s.Length != t.Length)
            return false;

        var charCount = new int[26];

        for (int i = 0; i < s.Length; i++)
        {
            charCount[s[i] - 'a']++;
            charCount[t[i] - 'a']--;
        }

        foreach (var c in charCount)
        {
            if (c == 0)
                continue;

            return false;
        }

        return true;
    }
}