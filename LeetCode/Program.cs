//13. Roman to Integer
//https://leetcode.com/problems/roman-to-integer/
//
//Roman numerals are represented by seven different symbols: I, V, X, L, C, D and M.
// Symbol       Value
// I             1
// V             5
// X             10
// L             50
// C             100
// D             500
// M             1000
// For example, 2 is written as II in Roman numeral, just two ones added together. 12 is written as XII, which is simply X + II. The number 27 is written as XXVII, which is XX + V + II.
// 
// Roman numerals are usually written largest to smallest from left to right. However, the numeral for four is not IIII. Instead, the number four is written as IV. Because the one is before the five we subtract it making four. The same principle applies to the number nine, which is written as IX. There are six instances where subtraction is used:
// 
// I can be placed before V (5) and X (10) to make 4 and 9. 
// X can be placed before L (50) and C (100) to make 40 and 90. 
// C can be placed before D (500) and M (1000) to make 400 and 900.
// Given a roman numeral, convert it to an integer.

var solution = new Solution();
var input = string.Empty;
var result = 0;

input = "III";
result = solution.RomanToInt(input);
Console.WriteLine(result);

input = "LVIII";
result = solution.RomanToInt(input);
Console.WriteLine(result);

input = "MCMXCIV";
result = solution.RomanToInt(input);
Console.WriteLine(result);

// Проходим по строке и сравниваем значение текущего римского символа со следующим.
//
// Если текущий символ меньше следующего, его нужно вычесть.
// Например: IV -> I < V -> -1 + 5 = 4.
//
// В остальных случаях текущий символ прибавляем.
// Например: VI -> V > I -> 5 + 1 = 6.
//
// Цикл идет до предпоследнего символа, так как для сравнения
// нам нужен следующий символ. Последний символ всегда прибавляем.
//
// Time: O(n) — один проход по строке.
// Space: O(1) — используется словарь фиксированного размера из 7 символов.
public class Solution
{
    private readonly Dictionary<char, int> _map = new()
    {
        { 'I', 1 },
        { 'V', 5 },
        { 'X', 10 },
        { 'L', 50 },
        { 'C', 100 },
        { 'D', 500 },
        { 'M', 1000 },
    };

    public int RomanToInt(string s)
    {
        var result = 0;

        for (var i = 0; i < s.Length - 1; i++)
        {
            var current = _map[s[i]];
            var next = _map[s[(i + 1)]];

            current *= current < next ? -1 : 1;
            result += current;
        }

        result += _map[s[^1]];
        return result;
    }
}