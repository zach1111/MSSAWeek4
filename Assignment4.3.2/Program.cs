/*
2. Write a program in C# Sharp to count the frequency of each element of an array.
Test Data :
Input the number of elements to be stored in the array :3
Input 3 elements in the array :
element - 0 : 25
element - 1 : 12
element - 2 : 43
Expected Output :
Frequency of all elements of array :
25 occurs 1 times
12 occurs 1 times
43 occurs 1 times
*/


int arraySize; //declare because of scoping
while (true)
{
    Console.Write("Enter how many elements for array: ");
    if (int.TryParse(Console.ReadLine(), out arraySize))
    {
        break;
    }
}
int[] myArray = new int[arraySize];


for ( int i = 0 ; i < myArray.Length ; i++ )
{
    Console.Write($"Element {i} - ");
    if (!int.TryParse(Console.ReadLine(), out myArray[i]))
    {
        Console.WriteLine("Error - enter an integer!");
        i--;
    }
}

Dictionary<int, int> frequencies = new Dictionary<int, int>();

foreach (int i in myArray)
{
    frequencies[i] = frequencies.ContainsKey(i) ? frequencies[i] + 1 : 1; //establish entry if not in freqs dict or else increment
}

Console.WriteLine("frequency of each element in array:");
foreach (KeyValuePair<int, int> entry in frequencies)
{
    Console.WriteLine($"{entry.Key} occurs {entry.Value} times");
}