//459. Repeated Substring Pattern
//https://leetcode.com/problems/repeated-substring-pattern/
//Given a string s, check if it can be constructed by taking a substring of it and appending multiple copies of the substring together.

var solution = new LPSSolution();
var result = false;
result = solution.RepeatedSubstringPattern("abab");
Console.WriteLine(result);
result = solution.RepeatedSubstringPattern("aba");
Console.WriteLine(result);
result = solution.RepeatedSubstringPattern("abcabcabcabc");
Console.WriteLine(result);
result = solution.RepeatedSubstringPattern("bb");
Console.WriteLine(result);

// Подход: удваиваем строку (s + s), удаляем первый и последний символ и проверяем, содержится ли исходная строка внутри.
// Если строка состоит из повторяющегося шаблона, она появится в одном из нетривиальных циклических сдвигов удвоенной строки.
//
// Time: O(n) Space: O(n)
public class DoubledStringSolution
{
    public bool RepeatedSubstringPattern(string s)
    {
        if (string.IsNullOrEmpty(s) || s.Length < 2)
            return false;

        var doubled = s + s;
        var sliced = doubled.Substring(1, doubled.Length - 2);
        return sliced.Contains(s);
    }
}

// Подход: перебираем все возможные длины повторяющегося блока от половины длины строки до 1.
// Рассматриваем только длины, которые являются делителями длины строки.
// Для каждого кандидата проверяем, совпадает ли каждый символ с символом, находящимся на один период левее.
//
// Time: O(n²) в худшем случае Space: O(1)
public class PeriodBruteForceSolution
{
    public bool RepeatedSubstringPattern(string s)
    {
        var length = s.Length;

        for (var step = length / 2; step >= 1; step--)
        {
            if (length % step != 0)
                continue;

            var match = true;

            for (var i = step; i < length; i++)
            {
                if (s[i] == s[i - step])
                    continue;

                match = false;
                break;
            }

            if (match)
                return true;
        }

        return false;
    }
}

// Подход: используем LPS (Longest Prefix Suffix) из алгоритма KMP.
// Последний элемент LPS содержит длину самого длинного собственного префикса строки, который одновременно является её суффиксом.
// Потенциальная длина повторяющегося блока равна: s.Length - lps[s.Length - 1].
// Если эта длина без остатка делит длину всей строки, значит строка состоит из повторений одного блока.
//
// Time: O(n) Space: O(n)
public class LPSSolution()
{
    public bool RepeatedSubstringPattern(string s)
    {
        var lps = BuildLPS(s);
        var length = lps[s.Length - 1];
        return length > 0 && s.Length % (s.Length - length) == 0;
    }

    private int[] BuildLPS(string pattern)
    {
        var lps = new int[pattern.Length];
        var length = 0;
        var i = 1;

        while (i < pattern.Length)
        {
            if (pattern[i] == pattern[length])
            {
                length++;
                lps[i] = length;
                i++;
            }
            else if (length > 0)
            {
                length = lps[length - 1];
            }
            else
            {
                lps[i] = 0;
                i++;
            }
        }

        return lps;
    }
}