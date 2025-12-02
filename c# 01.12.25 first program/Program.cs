namespace c__01._12._25_first_program;
using System.Dynamic;
using System.Net.NetworkInformation;


internal class Program
{

    static void Main(string[] args)
    {
        //        Завдання 1
        //Користувач вводить із клавіатури число в діапазоні від 1 до 100.Якщо число кратне 3(ділиться на 3 без залишку) потрібно вивести слово Fizz.
        //Якщо число кратне 5 потрібно вивести слово Buzz. Якщо число кратне 3 і 5 потрібно вивести Fizz Buzz. Якщо число не кратне не 3 і 5 потрібно вивести саме число.
        //Якщо користувач ввів значення не в діапазоні від 1 до 100 потрібно вивести повідомлення про помилку.
        //int num = 0;

        //do
        //{
        //    Console.Write("Enter num 1-100: ");
        //    num = Convert.ToInt32(Console.ReadLine());

        //    if (num >= 1 && num <= 100)
        //    {
        //        if (num % 3 != 0 && num % 5 != 0)
        //            Console.WriteLine($"Chislo: {num}");
        //        else if (num % 3 == 0 && num % 5 == 0)
        //            Console.WriteLine("Fizz Buzz");
        //        else if (num % 3 == 0)
        //            Console.WriteLine("Fizz");
        //        else if (num % 5 == 0)
        //            Console.WriteLine("Buzz");
        //    }
        //    else
        //        Console.WriteLine("Enter error.");
        //} while (true);

        //        Завдання 2
        //Користувач вводить із клавіатури два числа. Перше число — це значення, друге число відсоток, який необхідно порахувати.
        //Наприклад, ми ввели з клавіатури 90 і 10.Потрібно вивести на екран 10 відсотків від 90.Результат: 9.

        //Console.Write("Enter number first - value : ");
        //int n, m;
        //n = Convert.ToInt32(Console.ReadLine());
        //Console.Write("Enter number second - interest : ");
        //m = Convert.ToInt32(Console.ReadLine());
        //Console.WriteLine($"value: {n}, interest: {m} = {n * m / 100} %");

        //        Завдання 3
        //Користувач вводить із клавіатури чотири цифри. Необхідно створити число, що містить ці цифри.
        //Наприклад, якщо з клавіатури введено 1, 5, 7, 8, тоді потрібно сформувати число 1578.
        //int num;
        //int sum = 0;
        //int f = 1000;
        //do
        //{

        //    Console.Write("Enter num : ");
        //    num = Convert.ToInt32(Console.ReadLine());

        //    if (num >= 1 && num <= 9)
        //    {

        //        sum += (num % 10) * f;
        //        f /= 10;

        //    }
        //    else
        //        Console.WriteLine("Enter error.");
        //    if (f == 0)
        //        break;
        //} while (true);

        //if (f == 0)
        //    Console.WriteLine($"Number: {sum}");
        //else
        //    Console.WriteLine("Error number.");

        //        Завдання 4
        //Користувач вводить шестизначне число. Після чого користувач вводить номери розрядів для обміну цифр.
        //Наприклад, якщо користувач ввів один і шість -це означає, що треба обміняти місцями першу і шосту цифри.
        //Число 723895 має перетворитися на 523897.
        //Якщо користувач ввів не шестизначне число, потрібно вивести повідомлення про помилку.
        string inputNum;
        string newNum = "Hello";
        int first = 0, second = 0;
        int f = 0;
        while (true)
        {
            Console.Write("Enter number (100000 <= number <= 999999): ");
            inputNum = Console.ReadLine();

            if (inputNum.Length == 6 && inputNum.All(char.IsDigit))
            {

                do
                {
                    Console.Write($"Enter first digit of a number: ");
                    first = Convert.ToInt32(Console.ReadLine());
                    Console.Write($"Enter second digit of a number: ");
                    second = Convert.ToInt32(Console.ReadLine());

                    if (first >= 1 && second <= 6 && first != second)
                    {
                        char[] numChar = inputNum.ToCharArray();
                        char temp = numChar[first - 1];
                        numChar[first - 1] = numChar[second - 1];
                        numChar[second - 1] = temp;
                        newNum = new string(numChar);
                        f = 1;
                        break;
                    }
                    else
                        Console.WriteLine("Index error. Please Enter index again.");
                } while (true);
            }
            else
                Console.WriteLine("Enter error.");
            if (f == 1)
            {
                break;
            }
        }

        if (f == 1)
        {
            Console.WriteLine($"Original number: {inputNum} ");
            Console.WriteLine($"Positions for exchange: {first} and {second}");
            Console.WriteLine($"Result number: {newNum}");
        }
        else
            Console.WriteLine("Nomber is Empty.");

    }
}


