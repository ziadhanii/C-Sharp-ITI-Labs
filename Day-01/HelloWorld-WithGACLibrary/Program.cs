using MyLibraryClass_LibraryDotNETFramework;
using System;

namespace Lab1Task1ConsoleAppDotNETFramework
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World");

            int x = 10;
            int y = 20;

            Console.WriteLine($"x = {x}, y = {y}");


            Helper.SayHello();
            Console.ReadKey();

        }
    }
}


