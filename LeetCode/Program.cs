//709. To Lower Case
//https://leetcode.com/problems/to-lower-case/

//Given a string s, return the string after replacing every uppercase letter with the same lowercase letter.

var solution = new BuiltInSolution();
var result = string.Empty;
var input = string.Empty;

input = "Hello";
result = solution.ToLowerCase(input);
Console.WriteLine(result);

input = "here";
result = solution.ToLowerCase(input);
Console.WriteLine(result);

input = "LOVELY";
result = solution.ToLowerCase(input);
Console.WriteLine(result);

// Переводит заглавные ASCII-буквы в строчные,
// используя числовую разницу между 'A' и 'a'.
//
// В ASCII:
// 'A' = 65
// 'a' = 97
// Разница = 32
//
// Поэтому, прибавив ('a' - 'A') к коду заглавной буквы,
// получаем код соответствующей строчной буквы.
//
// Время:  O(n)
// Память: O(n)
public class AsciiOffsetSolution
{
    public string ToLowerCase(string s)
    {
        var result = s.ToCharArray();
        var offset = 'a' - 'A';

        for (var i = 0; i < result.Length; i++)
        {
            if (result[i] >= 'A' && result[i] <= 'Z')
                result[i] = (char)(result[i] + offset);
        }

        return new(result);
    }
}


// Переводит заглавные ASCII-буквы в строчные
// с помощью побитовой операции OR.
//
// Заглавная и соответствующая ей строчная ASCII-буква
// отличаются одним битом:
//
// 'A' = 0100 0001
// 'a' = 0110 0001
//       ^
//       бит со значением 32
//
// Операция OR с 32 устанавливает этот бит в 1:
//
// 'A' | 32 -> 'a'
// 'B' | 32 -> 'b'
//
// Проверка диапазона A-Z обязательна,
// потому что "| 32" может изменить и другие ASCII-символы.
//
// Время:  O(n)
// Память: O(n)
public class BitwiseSolution
{
    public string ToLowerCase(string s)
    {
        var result = s.ToCharArray();

        for (var i = 0; i < result.Length; i++)
        {
            if (result[i] >= 'A' && result[i] <= 'Z')
                result[i] = (char)(result[i] | 32);
        }

        return new(result);
    }
}


// Использует встроенный метод .NET.
//
// Самый простой и читаемый вариант,
// если цель задачи — не ручная работа с ASCII.
//
// Время:  O(n)
// Память: O(n)
public class BuiltInSolution
{
    public string ToLowerCase(string s) => s.ToLower();
}