//1502. Can Make Arithmetic Progression From Sequence
//https://leetcode.com/problems/can-make-arithmetic-progression-from-sequence/
//
//A sequence of numbers is called an arithmetic progression if the difference between any two consecutive elements is the same.
// 
// Given an array of numbers arr, return true if the array can be rearranged to form an arithmetic progression. Otherwise, return false.

var solution = new SelectionSortSolution();
var nums = Array.Empty<int>();
var result = false;

nums = [3, 5, 1,];
result = solution.CanMakeArithmeticProgression(nums);
Console.WriteLine(result);

nums = [1, 2, 4,];
result = solution.CanMakeArithmeticProgression(nums);
Console.WriteLine(result);

// Подход: сначала сортируем массив с помощью Selection Sort,
// затем проверяем, одинакова ли разница между всеми соседними элементами.
//
// Selection Sort: O(n²)
// Проверка:       O(n)
// Итоговый Time:  O(n²)
// Space:          O(1)
public class SelectionSortSolution
{
    public bool CanMakeArithmeticProgression(int[] arr)
    {
        SelectionSort(arr);

        // Разницу первой пары используем как эталонную.
        var difference = arr[1] - arr[0];

        // Сравниваем разницу каждой следующей пары с эталонной.
        for (int i = 2; i < arr.Length; i++)
        {
            if (arr[i] - arr[i - 1] == difference)
                continue;

            return false;
        }

        return true;
    }

    // Selection Sort:
    // на каждой позиции ищем минимальный элемент
    // в оставшейся части массива и ставим его на текущую позицию.
    //
    // Time:  O(n²)
    // Space: O(1)
    private void SelectionSort(int[] arr)
    {
        var index = 0;
        var length = arr.Length;

        while (index < length - 1)
        {
            var minIndex = index;

            // Ищем минимальный элемент справа от текущей позиции.
            for (int i = index + 1; i < length; i++)
            {
                if (arr[i] >= arr[minIndex])
                    continue;

                minIndex = i;
            }

            // Если минимум находится в другом месте — переставляем.
            if (index != minIndex)
                (arr[index], arr[minIndex]) = (arr[minIndex], arr[index]);

            index++;
        }
    }
}

// Подход: вычисляем ожидаемую позицию каждого элемента без сортировки.
// Находим min и max, по ним определяем единственно возможную разницу.
// Затем для каждого числа вычисляем индекс, на котором оно должно находиться,
// и переставляем элементы на правильные позиции.
//
// Time:  O(n)
// Space: O(1)
public class IndexPlacementSolution
{
    public bool CanMakeArithmeticProgression(int[] arr)
    {
        var length = arr.Length;

        var min = int.MaxValue;
        var max = int.MinValue;

        foreach (var num in arr)
        {
            if (num < min)
                min = num;

            if (num > max)
                max = num;
        }

        // Все элементы одинаковые — прогрессия с разницей 0.
        if (min == max)
            return true;

        var range = max - min;

        // Разница прогрессии должна быть целым числом.
        if (range % (length - 1) != 0)
            return false;

        var difference = range / (length - 1);
        var index = 0;

        while (index < length)
        {
            // Значение, которое должно находиться на текущем индексе.
            var expectedValue = min + difference * index;

            if (arr[index] == expectedValue)
            {
                index++;
                continue;
            }

            var offset = arr[index] - min;

            // Число не попадает ни в одну позицию предполагаемой прогрессии.
            if (offset % difference != 0)
                return false;

            // Вычисляем индекс, на котором должно находиться текущее число.
            var targetIndex = offset / difference;

            // Такое значение уже занимает свою позицию — значит, есть дубликат.
            if (arr[targetIndex] == arr[index])
                return false;

            // Ставим текущее число на его правильную позицию.
            (arr[index], arr[targetIndex]) = (arr[targetIndex], arr[index]);
        }

        return true;
    }
}