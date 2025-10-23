using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Queue.Practice2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            

            Queue<string> queue = new Queue<string>();

            queue.Enqueue("Bagabag");
            queue.Enqueue("Villaverde");
            queue.Enqueue("Solano");
            queue.Enqueue("Bambang");
            queue.Enqueue("Aritao");
            queue.Enqueue("Ambaguio");
            queue.Enqueue("Santa Fe");
            printItems(queue);
            Console.WriteLine($"\nDequeue: {queue.Dequeue()}");
            Console.WriteLine($"Peek at the next item to dequeue {queue.Peek()}");
            Console.WriteLine($"Dequeue: {queue.Dequeue()}\n");
            Console.WriteLine("Result: ");
            printItems(queue);







        }
        public static void printItems(Queue<string> queue)
        {
            foreach (var item in queue) 
            {

                Console.WriteLine($"[{item}]");
        }

    }
}