/*
3. Write a program in C# Sharp to print all unique elements in an array.
Test Data :
Input the number of elements to be stored in the array :3
Input 3 elements in the array :
element - 0 : 1
element - 1 : 5
element - 2 : 1
Expected Output :
The unique elements found in the array are :
5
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

Console.WriteLine("Unique array elements:");
foreach (KeyValuePair<int, int> entry in frequencies)
{
    if (entry.Value == 1)
    {
        Console.Write(entry.Key + " ");
    }
}