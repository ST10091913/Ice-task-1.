using System;

namespace Exercise4
{
    
    class Pair<T1, T2> // learn 2022
    {
        public T1 First { get; set; }
        public T2 Second { get; set; }

        public Pair(T1 first, T2 second)
        {
            First = first;
            Second = second;
        }

        public void PrintPair()
        {
            Console.WriteLine($"Pair: ({First}, {Second})");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //   int and string
            Pair<int, string> pair1 = new Pair<int, string>(44, "pap");
            pair1.PrintPair();

            //  string and string
            Pair<string, string> pair2 = new Pair<string, string>("the heck", "goin on twin");
            pair2.PrintPair();
        }
    }
}
