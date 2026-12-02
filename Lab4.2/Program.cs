/*
2. Divisible by 2 or 3

Given two integers, write a method that returns their multiplication if they are both divisible by 2 or 3, otherwise returns their sum.

Expected input and output

DivisibleBy2Or3(15, 30) → 450 DivisibleBy2Or3(2, 90) → 180 DivisibleBy2Or3(7, 12) → 19
*/

int firstNum = 15;
int secondNum = 30;
Console.WriteLine($"Numbers ({firstNum}, {secondNum}) output {MultiplyOrSum(firstNum, secondNum)}");

firstNum = 2;
secondNum = 90;
Console.WriteLine($"Numbers ({firstNum}, {secondNum}) output {MultiplyOrSum(firstNum, secondNum)}");

firstNum = 7;
secondNum = 12;
Console.WriteLine($"Numbers ({firstNum}, {secondNum}) output {MultiplyOrSum(firstNum, secondNum)}");



int MultiplyOrSum(int FirstNum, int SecondNum)
{
    if ( (FirstNum % 2 == 0 || FirstNum % 3 == 0) && (SecondNum % 2 == 0 || SecondNum % 3 == 0) )
    {
        return FirstNum * SecondNum;
    }
    else
    {
        return FirstNum + SecondNum;
    }
}