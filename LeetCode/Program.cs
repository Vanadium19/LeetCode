//1822. Sign of the Product of an Array
//https://leetcode.com/problems/sign-of-the-product-of-an-array/
//
//Implement a function signFunc(x) that returns:
// 
// 1 if x is positive.
// -1 if x is negative.
// 0 if x is equal to 0.
// You are given an integer array nums. Let product be the product of all values in the array nums.
// 
// Return signFunc(product).

var solution = new Solution();
var nums = Array.Empty<int>();
var result = 0;

nums = [-1, -2, -3, -4, 3, 2, 1,];
result = solution.ArraySign(nums);
Console.WriteLine(result);

nums = [1, 5, 0, 2, -3,];
result = solution.ArraySign(nums);
Console.WriteLine(result);

nums = [-1, 1, -1, 1, -1,];
result = solution.ArraySign(nums);
Console.WriteLine(result);

// Проходим по массиву и считаем количество отрицательных чисел.
// Если встречаем 0, сразу возвращаем 0, так как всё произведение будет равно 0.
// Если количество отрицательных чисел чётное, произведение положительное.
// Если нечётное — произведение отрицательное.
//
// Time: O(n) — один проход по массиву.
// Space: O(1) — используем только одну дополнительную переменную.
public class Solution
{
    public int ArraySign(int[] nums)
    {
        var negativeCount = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] == 0)
                return 0;

            if (nums[i] < 0)
                negativeCount++;
        }

        return negativeCount % 2 == 0 ? 1 : -1;
    }
}