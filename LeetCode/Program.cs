//28. Find the Index of the First Occurrence in a String
//https://leetcode.com/problems/find-the-index-of-the-first-occurrence-in-a-string/

var solution = new KMPSolution();
var result = -1;
result = solution.StrStr("sadbutsad", "sad");
Console.WriteLine(result);
result = solution.StrStr("leetcode", "leeto");
Console.WriteLine(result);
result = solution.StrStr("mississippi", "issip");
Console.WriteLine(result);
result = solution.StrStr("aaa", "aaaa");
Console.WriteLine(result);

// Time: O(n + m), Space: O(m)
// n = haystack.Length, m = needle.Length
//
// KMP:
// 1. BuildLPS занимает O(m).
// 2. Поиск по haystack занимает O(n), потому что i не откатывается назад.
// 3. Дополнительная память O(m) нужна для массива LPS.
public class KMPSolution()
{
    public int StrStr(string haystack, string needle)
    {
        var lps = BuildLPS(needle);

        var i = 0;
        var j = 0;

        while (i < haystack.Length)
        {
            if (haystack[i] == needle[j])
            {
                i++;
                j++;

                if (j == needle.Length)
                    return i - j;
            }
            else if (j > 0)
            {
                j = lps[j - 1];
            }
            else
            {
                i++;
            }
        }

        return -1;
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
                length = 0;
                i++;
            }
        }

        return lps;
    }
}

// Time: O(n * m), Space: O(1)
//
// Для каждой потенциальной стартовой позиции в haystack
// пытаемся целиком сравнить needle.
//
// Простое и хорошо читаемое решение.
// Для этой задачи это хороший базовый алгоритмический вариант.
public class BruteForceSolution
{
    public int StrStr(string haystack, string needle)
    {
        for (var i = 0; i <= haystack.Length - needle.Length; i++)
        {
            var needleIndex = 0;

            for (var j = 0; j < needle.Length; j++)
            {
                if (haystack[i + j] == needle[j])
                    needleIndex++;
                else
                    break;
            }

            if (needleIndex == needle.Length)
                return i;
        }

        return -1;
    }
}

// Time: O(n * m), Space: O(1)
//
// Мое первое решение.
// По сути тот же brute force, но реализация грязная:
// - result, i и j одновременно управляют состоянием поиска;
// - j живет между итерациями внешнего while;
// - изменение result происходит внутри вложенного цикла;
// - control flow сложнее читать и проверять;
// - легко получить ошибку при изменении кода.
//
// BruteForceSolution выражает ту же идею значительно чище.
public class FirstSolution
{
    public int StrStr(string haystack, string needle)
    {
        if (needle.Length > haystack.Length)
            return -1;

        var result = 0;
        var j = 0;

        while (result < haystack.Length)
        {
            for (var i = result; i < haystack.Length; i++)
            {
                if (haystack[i] != needle[j])
                {
                    j = 0;
                    result++;
                    break;
                }

                if (++j == needle.Length)
                    return result;
            }
        }

        return -1;
    }
}

// Time: implementation-dependent, Space: implementation-dependent
//
// Идиоматичный вариант для обычного C#-кода.
// Реальную работу поиска выполняет стандартная библиотека .NET.
//
// StringComparison.Ordinal явно указывает,
// что сравниваем символы без culture-specific правил.
public class SyntacticSugarSolution
{
    public int StrStr(string haystack, string needle) => haystack.IndexOf(needle, StringComparison.Ordinal);
}