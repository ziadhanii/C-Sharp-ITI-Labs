namespace Day_02;

public class Program
{
    static void Main()
    {
        //char choice;

        //do
        //{
        //    Console.WriteLine("+ Summation");
        //    Console.WriteLine("- Subtraction");
        //    Console.WriteLine("* Multiplication");
        //    Console.WriteLine("/ Division");
        //    Console.WriteLine("e Exit");
        //    Console.Write("Please Enter Operation : ");

        //    choice = char.Parse(Console.ReadLine());

        //    if (choice == 'e')
        //        break;

        //    Console.Write("Enter First Number: ");
        //    int x = int.Parse(Console.ReadLine());

        //    Console.Write("Enter Second Number: ");
        //    int y = int.Parse(Console.ReadLine());

        //    switch (choice)
        //    {
        //        case '+':
        //            Console.WriteLine($"Result = {x + y}");
        //            break;

        //        case '-':
        //            Console.WriteLine($"Result = {x - y}");
        //            break;

        //        case '*':
        //            Console.WriteLine($"Result = {x * y}");
        //            break;

        //        case '/':
        //            if (y != 0)
        //                Console.WriteLine($"Result = {x / y}");
        //            else
        //                Console.WriteLine("Can't divide by '0' ");
        //            break;

        //        default:
        //            Console.WriteLine("invalid choice");
        //            break;
        //    }

        //    Console.WriteLine("====================================");
        //} while (choice != 'e');


        //***********************************Task 2 * **********************************


        //Console.Write("FN: ");
        //int fn = int.Parse(Console.ReadLine());

        //Console.Write("SN: ");
        //int sn = int.Parse(Console.ReadLine());

        //int evenSum = 0;
        //int oddSum = 0;

        //Console.Write("Even: ");
        //for (int i = fn; i <= sn; i++)
        //{
        //    if (i % 2 == 0)
        //    {
        //        Console.Write(i);
        //        evenSum += i;

        //        if (i + 2 <= sn)
        //            Console.Write(",");
        //    }
        //}

        //Console.WriteLine();

        //Console.WriteLine("Sum Of Even = " + evenSum);

        //Console.Write("Odd: ");

        //for (int i = fn; i <= sn; i++)
        //{
        //    if (i % 2 != 0)
        //    {
        //        Console.Write(i);
        //        oddSum += i;

        //        if (i + 2 <= sn)
        //            Console.Write(",");
        //    }
        //}

        //Console.WriteLine();

        //Console.WriteLine("Sum Of Odd = " + oddSum);

        //int diff;
        //if (evenSum > oddSum)
        //    diff = evenSum - oddSum;
        //else
        //    diff = oddSum - evenSum;

        //Console.WriteLine("EvenSummation - OddSummation = " + diff);

        //  ***********************************  Task 3  ***********************************


        Console.Write("Enter size of array: ");
        int n = int.Parse(Console.ReadLine());

        int[] arr = new int[n];

        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write($"Enter element [{i}]: ");
            arr[i] = int.Parse(Console.ReadLine());
        }

        int MaxDist = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = arr.Length - 1; j > i; j--)
            {
                if (arr[i] == arr[j])
                {
                    int dist = j - i - 1;

                    if (dist > MaxDist)
                        MaxDist = dist;

                    break;
                }
            }
        }

        Console.WriteLine("long dist is = " + MaxDist);
    }
}