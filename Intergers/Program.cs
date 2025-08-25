using System;

class Program
{
    public static int SumEvenNumbers(int[] numbers)
    {
        if (numbers == null)
            throw new ArgumentNullException(nameof(numbers));

        int sum = 0;
        foreach (int num in numbers)
        {
            if (num % 2 == 0)
            {
                sum += num;
            }
        }
        return sum;
    }

    static void Main(string[] args)
    {
        int[] nums = { 1, 2, 3, 4, 5, 6 };
        int result = SumEvenNumbers(nums);
        Console.WriteLine("Sum of even numbers: " + result);
    }
}