int[] numbers = {45, 56, 49, 12, 5};
int sum = 0;

foreach(int number in numbers)
{
    sum += number;
}

Console.WriteLine($"Sum: {sum}");