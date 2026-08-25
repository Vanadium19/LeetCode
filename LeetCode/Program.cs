//66. Plus One
//https://leetcode.com/problems/plus-one/
//You are given a large integer represented as an integer array digits, where each digits[i] is the ith digit of the integer.
//The digits are ordered from most significant to least significant in left-to-right order.
//The large integer does not contain any leading 0's.
// 
// Increment the large integer by one and return the resulting array of digits.

var solution = new InPlaceSolution();

var digits = new int[]
{
    1,
    2,
    3,
};

digits = solution.PlusOne(digits);
Print(digits);

void Print(int[] ints)
{
    foreach (var num in ints)
        Console.Write(num);

    Console.WriteLine();
}

// Подход: изменение исходного массива справа налево.
//
// Идём с конца массива.
// Если текущая цифра меньше 9, увеличиваем её на 1 и сразу возвращаем результат.
// Если цифра равна 9, превращаем её в 0 и продолжаем перенос влево.
//
// Если прошли весь массив, значит все цифры были равны 9.
// Например: [9, 9, 9] -> [1, 0, 0, 0].
//
// Time: O(n) в худшем случае.
// Space: O(1) дополнительной памяти.
// Новый массив создаётся только если все цифры равны 9.
public class InPlaceSolution
{
    public int[] PlusOne(int[] digits)
    {
        for (int i = digits.Length - 1; i >= 0; i--)
        {
            if (digits[i] != 9)
            {
                digits[i]++;
                return digits;
            }

            digits[i] = 0;
        }

        digits = new int[digits.Length + 1];
        digits[0] = 1;

        return digits;
    }
}

// Подход: явный перенос carry.
//
// Начальный carry = 1, потому что нам нужно прибавить единицу.
// Для каждой цифры справа налево складываем текущую цифру и carry.
// Последнюю цифру суммы записываем обратно в массив,
// а десятки становятся новым carry.
//
// Если carry стал равен 0, дальнейшая обработка не нужна.
// Если после прохода carry остался равен 1,
// значит исходное число состояло только из девяток.
//
// Time: O(n) в худшем случае.
// Space: O(1) дополнительной памяти.
// Новый массив создаётся только если все цифры равны 9.
public class CarryInPlaceSolution
{
    public int[] PlusOne(int[] digits)
    {
        var carry = 1;

        for (int i = digits.Length - 1; i >= 0; i--)
        {
            carry += digits[i];

            digits[i] = carry % 10;
            carry /= 10;

            if (carry == 0)
                return digits;
        }

        digits = new int[digits.Length + 1];
        digits[0] = 1;

        return digits;
    }
}

// Подход: построение нового результата через LinkedList.
//
// Идём по исходному массиву справа налево и используем carry.
// Каждую вычисленную цифру добавляем в начало LinkedList,
// поэтому результат сразу формируется в правильном порядке.
//
// Если после обработки всех цифр остался carry,
// добавляем его в начало.
//
// В конце LinkedList преобразуется в массив.
//
// Time: O(n).
// Space: O(n), потому что создаётся отдельный LinkedList
// с узлом для каждой цифры, а затем ещё результирующий массив.
public class LinkedListCarrySolution
{
    public int[] PlusOne(int[] digits)
    {
        var list = new LinkedList<int>();
        var carry = 1;

        for (int i = digits.Length - 1; i >= 0; i--)
        {
            carry += digits[i];

            list.AddFirst(carry % 10);
            carry /= 10;
        }

        if (carry > 0)
            list.AddFirst(carry);

        return list.ToArray();
    }
}

// Подход: построение результата через Stack.
//
// Идём по цифрам справа налево.
// Пока единица ещё не была успешно прибавлена:
// - 9 превращаем в 0 и продолжаем перенос;
// - цифру меньше 9 увеличиваем на 1 и прекращаем перенос.
//
// Остальные цифры просто копируются в стек.
// Благодаря LIFO-порядку Stack.ToArray() возвращает цифры
// в нужном порядке.
//
// Если перенос прошёл через весь массив,
// добавляем дополнительную 1.
//
// Time: O(n).
// Space: O(n), потому что создаётся отдельный Stack
// для хранения всех цифр результата.
public class StackResultSolution
{
    public int[] PlusOne(int[] digits)
    {
        var result = new Stack<int>();
        var shouldAddOne = true;

        for (var i = 1; i <= digits.Length; i++)
        {
            if (shouldAddOne)
            {
                if (digits[^i] == 9)
                {
                    result.Push(0);
                }
                else
                {
                    result.Push(digits[^i] + 1);
                    shouldAddOne = false;
                }
            }
            else
            {
                result.Push(digits[^i]);
            }
        }

        if (shouldAddOne)
            result.Push(1);

        return result.ToArray();
    }
}