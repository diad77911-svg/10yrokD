using System;
using System.Collections.Generic;

namespace GenericsPractical
{
    class Program
    {
        static void Main(string[] args)
        {
           

            
            Console.WriteLine("Завдання 1: Max = " + Utils.Max(10, 25, 15));
            Console.WriteLine("Завдання 2: Min = " + Utils.Min(10.5, 3.2, 7.8));

            
            int[] numbers = { 1, 2, 3, 4, 5, 6 };
            Console.WriteLine("Завдання 3: Сума = " + Utils.Sum(numbers));

            
            MyStack<int> stack = new MyStack<int>();
            stack.Push(100);
            stack.Push(200);
            stack.Push(300);
            Console.WriteLine($"\nStack Count: {stack.Count}");
            Console.WriteLine($"Peek: {stack.Peek()}");
            Console.WriteLine($"Pop: {stack.Pop()}");
            Console.WriteLine($"Stack Count після Pop: {stack.Count}");

            
            MyQueue<string> queue = new MyQueue<string>();
            queue.Enqueue("Перший");
            queue.Enqueue("Другий");
            queue.Enqueue("Третій");
            Console.WriteLine($"\nQueue Count: {queue.Count}");
            Console.WriteLine($"Peek: {queue.Peek()}");
            Console.WriteLine($"Dequeue: {queue.Dequeue()}");
            Console.WriteLine($"Queue Count після Dequeue: {queue.Count}");

            List<int> list = new List<int> { 5, 12, 18, 22, 25, 30, 35 };
            var result = Utils.FilterByTwoCriteria(list,
                x => x > 15,
                x => x % 5 == 0);

            Console.WriteLine("\nЗавдання 6: Елементи, що задовольняють обидва критерії:");
            Console.WriteLine(string.Join(", ", result));

            Console.ReadKey();
        }
    }
}