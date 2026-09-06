//682. Baseball Game
//https://leetcode.com/problems/baseball-game/
//
//You are keeping the scores for a baseball game with strange rules. At the beginning of the game, you start with an empty record.
// 
// You are given a list of strings operations, where operations[i] is the ith operation you must apply to the record and is one of the following:
// 
// An integer x.
// Record a new score of x.
// '+'.
// Record a new score that is the sum of the previous two scores.
// 'D'.
// Record a new score that is the double of the previous score.
// 'C'.
// Invalidate the previous score, removing it from the record.
// Return the sum of all the scores on the record after applying all the operations.
// 
// The test cases are generated such that the answer and all intermediate calculations fit in a 32-bit integer and that all operations are valid.

var solution = new ListSolution();
var result = 0;
var input = Array.Empty<string>();

input = ["5", "2", "C", "D", "+",];
result = solution.CalPoints(input);
Console.WriteLine(result);

input = ["5", "-2", "4", "C", "D", "9", "+", "+",];
result = solution.CalPoints(input);
Console.WriteLine(result);

input = ["1", "C",];
result = solution.CalPoints(input);
Console.WriteLine(result);

// Решение через массив, используемый как стек.
// count указывает на следующую свободную позицию.
// При "C" достаточно уменьшить count — физически удалять элемент не нужно.
//
// Time:  O(n)
// Space: O(n)
public class ArrayStackSolution
{
    public int CalPoints(string[] operations)
    {
        var scores = new int[operations.Length];
        var count = 0;

        foreach (var op in operations)
        {
            switch (op)
            {
                case "+":
                    scores[count] = scores[count - 1] + scores[count - 2];
                    count++;
                    break;

                case "D":
                    scores[count] = scores[count - 1] * 2;
                    count++;
                    break;

                case "C":
                    count--;
                    break;

                default:
                    scores[count] = int.Parse(op);
                    count++;
                    break;
            }
        }

        var sum = 0;

        for (int i = 0; i < count; i++)
            sum += scores[i];

        return sum;
    }
}

// Решение через классический Stack<int>.
// Push добавляет результат, Pop удаляет последний, Peek получает последний.
// Для "+" временно извлекаем последний элемент, чтобы получить предпоследний.
//
// Time:  O(n)
// Space: O(n)
public class StackSolution
{
    public int CalPoints(string[] operations)
    {
        var stack = new Stack<int>();

        foreach (var op in operations)
        {
            switch (op)
            {
                case "+":
                    var last = stack.Pop();
                    var previous = stack.Peek();

                    stack.Push(last);
                    stack.Push(last + previous);
                    break;

                case "D":
                    stack.Push(stack.Peek() * 2);
                    break;

                case "C":
                    stack.Pop();
                    break;

                default:
                    stack.Push(int.Parse(op));
                    break;
            }
        }

        return stack.Sum();
    }
}

// Решение через List<int>, используемый как стек.
// List удобен тем, что позволяет напрямую обращаться
// к последнему list[^1] и предпоследнему list[^2] элементам.
//
// Time:  O(n)
// Space: O(n)
public class ListSolution
{
    public int CalPoints(string[] operations)
    {
        var list = new List<int>();

        foreach (var op in operations)
        {
            switch (op)
            {
                case "+":
                    list.Add(list[^1] + list[^2]);
                    break;

                case "D":
                    list.Add(list[^1] * 2);
                    break;

                case "C":
                    list.RemoveAt(list.Count - 1);
                    break;

                default:
                    list.Add(int.Parse(op));
                    break;
            }
        }

        return list.Sum();
    }
}