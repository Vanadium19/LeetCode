//283. Move Zeroes
//https://leetcode.com/problems/move-zeroes/
//Given an integer array nums, move all 0's to the end of it while maintaining the relative order of the non-zero elements.
//Note that you must do this in-place without making a copy of the array.

var solution = new TwoPointersMoveSolution();

var input = new[]
{
    0,
    1,
    0,
    3,
    12,
};

solution.MoveZeroes(input);
Print(input);

input =
[
    0,
];

solution.MoveZeroes(input);
Print(input);

void Print(int[] ints)
{
    foreach (var num in ints)
        Console.Write(num);

    Console.WriteLine();
}


//Два указателя: поиск нуля и ненулевого элемента справа
//
// zeroIndex указывает на позицию с нулём, которую нужно заполнить.
// searchIndex движется справа от него и ищет следующий ненулевой элемент.
// Когда ненулевой элемент найден, переносим его на место нуля, а его старую позицию заменяем нулём.
// Каждый указатель движется только вперёд, поэтому весь массив обрабатывается за линейное время.
//
// Time: O(n) Space: O(1)
public class TwoPointersMoveSolution
{
    public void MoveZeroes(int[] nums)
    {
        var zeroIndex = 0;

        while (zeroIndex < nums.Length)
        {
            if (nums[zeroIndex] != 0)
            {
                zeroIndex++;
                continue;
            }

            var searchIndex = zeroIndex + 1;

            while (searchIndex < nums.Length && nums[searchIndex] == 0)
                searchIndex++;

            if (searchIndex == nums.Length)
                return;

            nums[zeroIndex] = nums[searchIndex];
            nums[searchIndex] = 0;

            zeroIndex++;
        }
    }
}


//Уплотнение ненулевых элементов
//
// insertPosition хранит позицию, куда нужно записать следующий ненулевой элемент.
// Сначала одним проходом переносим все ненулевые элементы в начало массива, сохраняя их исходный порядок.
// После этого все позиции от insertPosition до конца массива заполняем нулями.
// Это один из самых простых вариантов решения: сначала формируем правильную ненулевую часть массива, затем отдельно формируем хвост из нулей.
//
// Time: O(n) Space: O(1)
public class CompactNonZeroSolution
{
    public void MoveZeroes(int[] nums)
    {
        var insertPosition = 0;

        for (var readPosition = 0; readPosition < nums.Length; readPosition++)
        {
            if (nums[readPosition] == 0)
                continue;

            nums[insertPosition] = nums[readPosition];
            insertPosition++;
        }

        for (var i = insertPosition; i < nums.Length; i++)
            nums[i] = 0;
    }
}


//Two Pointers + Swap
//
// writeIndex указывает на позицию, куда должен попасть следующий ненулевой элемент.
// readIndex проходит по всему массиву и ищет ненулевые значения.
// Когда readIndex находит ненулевой элемент, меняем его местами с элементом на writeIndex и двигаем writeIndex вперёд.
// Если writeIndex == readIndex, элемент уже находится на правильном месте, поэтому swap делать не нужно.
// В результате слева постепенно формируется последовательность ненулевых элементов, а нули естественным образом перемещаются вправо.
//
// Time: O(n) Space: O(1)
public class TwoPointersSwapSolution
{
    public void MoveZeroes(int[] nums)
    {
        var writeIndex = 0;

        for (var readIndex = 0; readIndex < nums.Length; readIndex++)
        {
            if (nums[readIndex] == 0)
                continue;

            if (writeIndex != readIndex)
                (nums[writeIndex], nums[readIndex]) = (nums[readIndex], nums[writeIndex]);

            writeIndex++;
        }
    }
}

// Сдвиг элементов влево
//
// Находим первый ноль и последний ненулевой элемент.
// Затем все элементы между ними сдвигаем на одну позицию влево, а освободившуюся позицию справа заполняем нулём.
// После каждого такого сдвига снова ищем первый ноль и последний ненулевой элемент.
// Решение работает, но из-за повторных поисков и сдвигов массива в худшем случае имеет квадратичную сложность.
//
// Time:  O(n²) Space: O(1)
public class ShiftElementsSolution
{
    public void MoveZeroes(int[] nums)
    {
        var zeroIndex = GetStartZeroIndex(nums);
        var nonZeroIndex = GetEndNonZeroIndex(nums);

        if (zeroIndex < 0 || nonZeroIndex < 0)
            return;

        while (zeroIndex < nonZeroIndex)
        {
            for (var i = zeroIndex + 1; i <= nonZeroIndex; i++)
                nums[i - 1] = nums[i];

            nums[nonZeroIndex] = 0;

            zeroIndex = GetStartZeroIndex(nums);
            nonZeroIndex = GetEndNonZeroIndex(nums);
        }
    }

    private int GetStartZeroIndex(int[] nums)
    {
        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] == 0)
                return i;
        }

        return -1;
    }

    private int GetEndNonZeroIndex(int[] nums)
    {
        for (var i = nums.Length - 1; i >= 0; i--)
        {
            if (nums[i] != 0)
                return i;
        }

        return -1;
    }
}