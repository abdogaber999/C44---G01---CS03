namespace Assignment_Session03_Solution
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1-Write a program that takes a number from the user then print yes if that number can be divided by 3 and 4 otherwise print no.

            Console.Write("Enter a number: ");
            int number = int.Parse(Console.ReadLine());

            if (number % 3 == 0 && number % 4 == 0)
            {
                Console.WriteLine("Yes");
            }
            else
            {
                Console.WriteLine("No");
            }

            #endregion

            #region Q2-Write a program that allows the user to insert an integer then print negative if it is negative number otherwise print positive.
            Console.Write("Enter a number: ");
            int number = int.Parse(Console.ReadLine());

            if (number >= 0)
            {
                Console.WriteLine("Positive");
            }
            else
            {
                Console.WriteLine("Negative");
            }


            #endregion

            #region Q3-Write a program that takes 3 integers from the user then prints the max element and the min element.
            Console.Write("Enter first number: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            int num2 = int.Parse(Console.ReadLine());

            Console.Write("Enter third number: ");
            int num3 = int.Parse(Console.ReadLine());

            int max = num1;
            int min = num1;

            if (num2 > max)
                max = num2;
            if (num3 > max)
                max = num3;

            if (num2 < min)
                min = num2;
            if (num3 < min)
                min = num3;

            Console.WriteLine("max element = " + max);
            Console.WriteLine("min element = " + min);
            #endregion

            #region Q4-Write a program that allows the user to insert an integer number then check If a number is even or odd.
            Console.Write("Enter a number: ");
            int number = int.Parse(Console.ReadLine());

            if (number % 2 == 0)
            {
                Console.WriteLine("Even Number");
            }
            else
            {
                Console.WriteLine("Odd Number");
            }
            #endregion

            #region Q5-Write a program that takes character from the user then if it is a vowel chars (a,e,I,o,u) then print (vowel) otherwise print (consonant).

            Console.Write("Enter a character: ");
            char ch = char.Parse(Console.ReadLine().ToLower());

            if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
            {
                Console.WriteLine("Vowel");
            }
            else
            {
                Console.WriteLine("Consonant");
            }

            #endregion

            //

        }
    }
}
