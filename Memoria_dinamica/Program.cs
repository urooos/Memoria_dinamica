List<int> numbers = new List<int>();
Console.WriteLine("Memory used for the list: " + numbers.Capacity);
Console.WriteLine("");


for (int i = 1; i <= 20; i++)
{
    numbers.Add(i);
}
foreach (var item in numbers)
{
    Console.Write(item + " ");
}
Console.WriteLine("\nMemory capacity used by the list: " + numbers.Capacity);
Console.WriteLine("");


for (int i = 20; i > 10; i--)
{
    numbers.Remove(i);
}
foreach (var item in numbers)
{
    Console.Write(item + " ");
}
Console.WriteLine("\nCapacity used after using remove: " + numbers.Capacity);
Console.WriteLine("");


// Deletes the excess capacity of the list to avoid wasting memory
numbers.TrimExcess();
Console.WriteLine("Capacity used by the list after using TrimExcess: " + numbers.Capacity);
Console.ReadKey();