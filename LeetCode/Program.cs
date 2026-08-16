// 1768. Merge Strings Alternately

using System.Text;

var solution = new BestSolution();
var result = solution.MergeAlternately("abc", "pqr");
Console.WriteLine(result);
result = solution.MergeAlternately("ab", "pqrs");
Console.WriteLine(result);
result = solution.MergeAlternately("abcd", "pq");
Console.WriteLine(result);

//Time: O(n + m), Space: O(n + m)
public class BestSolution
{
    public string MergeAlternately(string word1, string word2)
    {
        var length1 = word1.Length;
        var length2 = word2.Length;
        var minLength = length1 < length2 ? length1 : length2;

        var i = 0;
        var resultBuilder = new StringBuilder(length1 + length2);

        while (i < minLength)
        {
            resultBuilder.Append(word1[i]);
            resultBuilder.Append(word2[i]);
            i++;
        }

        if (i < length1)
            resultBuilder.Append(word1[i..]);

        if (i < length2)
            resultBuilder.Append(word2[i..]);

        return resultBuilder.ToString();
    }
}

//Time: O((n + m)²), Space: O(n + m)
public class FirstSolution
{
    public string MergeAlternately(string word1, string word2)
    {
        var result = string.Empty;

        for (var i = 0; i < word1.Length; i++)
        {
            result += word1[i];

            if (i < word2.Length)
                result += word2[i];
        }

        if (word2.Length > word1.Length)
            result += word2[word1.Length..];

        return result;
    }
}