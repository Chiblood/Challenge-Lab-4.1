/* Challenge Lab 4.1
1. If number contains 3

Write a method that checks if given number (positive integer) contains digit 3. Do not convert number to other type. Do not use built-in functions like Contains(), StartsWith(), etc.

Expected input and output

IfNumberContains3(7201432) → true IfNumberContains3(87501) → false
*/
public class ChallengeLab4_1
{
    public static bool IfNumberContains3(int number)
    {
        while (number > 0)
        {
            int digit = number % 10;
            if (digit == 3)
            {
                return true;
            }
            number /= 10;
        }
        return false;
    }
    public static void Main(string[] args)
    {
        System.Console.WriteLine(IfNumberContains3(7201432)); // true
        System.Console.WriteLine(IfNumberContains3(87501));   // false
    }
}