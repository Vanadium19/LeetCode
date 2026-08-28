//896. Monotonic Array
//https://leetcode.com/problems/monotonic-array/
//
//An array is monotonic if it is either monotone increasing or monotone decreasing.
// 
// An array nums is monotone increasing if for all i <= j, nums[i] <= nums[j]. An array nums is monotone decreasing if for all i <= j, nums[i] >= nums[j].
// 
// Given an integer array nums, return true if the given array is monotonic, or false otherwise.

var solution = new Solution();
var nums = Array.Empty<int>();
var result = false;

nums = [1, 2, 2, 3,];
result = solution.IsMonotonic(nums);
Console.WriteLine(result);

nums = [6, 5, 4, 4,];
result = solution.IsMonotonic(nums);
Console.WriteLine(result);

nums = [1, 3, 2,];
result = solution.IsMonotonic(nums);
Console.WriteLine(result);

// Проходим по массиву и отслеживаем, встречалось ли движение вверх или вниз.
// Если текущий элемент меньше следующего — массив имеет возрастающее направление.
// Если текущий элемент больше следующего — массив имеет убывающее направление.
// Равные элементы не влияют на монотонность.
// Если встретились оба направления, массив не является монотонным.
// Если дошли до конца, значит массив монотонный.
//
// Time: O(n) — один проход по массиву.
// Space: O(1) — используется только две дополнительные переменные.
public class Solution
{
    public bool IsMonotonic(int[] nums)
    {
        var increasing = false;
        var decreasing = false;

        for (int i = 0; i < nums.Length - 1; i++)
        {
            if (nums[i] > nums[i + 1])
                decreasing = true;

            if (nums[i] < nums[i + 1])
                increasing = true;

            if (increasing && decreasing)
                return false;
        }

        return true;
    }
}