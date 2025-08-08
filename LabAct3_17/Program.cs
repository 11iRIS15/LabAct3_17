using System;

class Activity17
{
    static bool IsPrime(int number)
    {
        if (number <= 1) return false;
        for (int i = 2; i <= Math.Sqrt(number); i++)
            if (number % i == 0) return false;
        return true;
    }

    static void Main()
    {
        int[] numbers = new int[8];

        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"Enter whole number #{i + 1}: ");
            numbers[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nClassification:");
        foreach (int num in numbers)
        {
            string primeStatus = IsPrime(num) ? "Prime" : "Not Prime";
            string binary = Convert.ToString(num, 2);
            string evenOdd = num % 2 == 0 ? "Even" : "Odd";

            Console.WriteLine($"Number: {num} → {primeStatus}, Binary: {binary}, {evenOdd}");
        }
    }
}
