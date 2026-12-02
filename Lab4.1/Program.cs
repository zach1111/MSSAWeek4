/*
1. If number contains 3

Write a method that checks if given number (positive integer) contains digit 3. Do not convert number to other type. Do not use built-in functions like Contains(), StartsWith(), etc.

Expected input and output

IfNumberContains3(7201432) → true IfNumberContains3(87501) → false
*/

int testNumber = 1203421;
Console.WriteLine($"Testnumber {testNumber}, contains 3: {CheckForThree(testNumber)}");

bool CheckForThree(int NumToTest)
{
    while (NumToTest > 0)
    {
        if (NumToTest % 10 == 3) //check least significant digit for 3
        {
            return true;
        }
        else
        {
            NumToTest = NumToTest/10; //get rid of least significant digit
        }
    }
    return false;
}