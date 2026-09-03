//58. Length of Last Word
//https://leetcode.com/problems/length-of-last-word/description/
//
//Given a string s consisting of words and spaces, return the length of the last word in the string.
// 
// A word is a maximal substring consisting of non-space characters only.

var solution = new ReverseTraversalSolution();
var result = 0;
var input = string.Empty;

input = "Hello World";
result = solution.LengthOfLastWord(input);
Console.WriteLine(result);

input = "   fly me   to   the moon  ";
result = solution.LengthOfLastWord(input);
Console.WriteLine(result);

input = "luffy is still joyboy";
result = solution.LengthOfLastWord(input);
Console.WriteLine(result);

// Approach: Reverse Traversal
// Идём по строке справа налево.
// Пропускаем пробелы в конце, затем считаем символы последнего слова.
// Как только после начала слова встречаем пробел — останавливаемся.
//
// Time: O(n)
// Space: O(1)
public class ReverseTraversalSolution
{
    public int LengthOfLastWord(string s)
    {
        var length = 0;

        for (int i = s.Length - 1; i >= 0; i--)
        {
            if (s[i] != ' ')
                length++;
            else if (length > 0)
                break;
        }

        return length;
    }
}

// Approach: Built-in Methods
// Удаляем пробелы по краям строки, разбиваем её на слова
// и возвращаем длину последнего слова.
//
// Time: O(n)
// Space: O(n) — создаются дополнительные строки/массив.
public class BuiltInMethodsSolution
{
    public int LengthOfLastWord(string s) => s.Trim().Split(" ").Last().Length;
}