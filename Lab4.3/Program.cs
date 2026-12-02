/*
3. Write a function that reverses a string. The input string is given as an array of characters s.
You must do this by modifying the input array in-place. (Problem 344 in leetcode)
Example 1:
Input: s = ["h","e","l","l","o"]
Output: ["o","l","l","e","h"]
Example 2:
Input: s = ["H","a","n","n","a","h"]
Output: ["h","a","n","n","a","H"]
*/

char[] myString = { 'h', 'e', 'l', 'l', 'o'};


Console.Write($"Input {string.Join(", ",myString)}\t");
StringReverser(myString);
Console.WriteLine($"Output {string.Join(", ",myString)}");


void StringReverser(char[] StringToReverse)
{
    char holdChar;

    for ( int i = 0; i < StringToReverse.Length/2; i++ )
    {
        holdChar = StringToReverse[i];
        StringToReverse[i] = StringToReverse[StringToReverse.Length-1-i];
        StringToReverse[StringToReverse.Length-1-i] = holdChar;
    }
    return;

}