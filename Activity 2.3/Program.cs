using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Activity_2._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true) {
                var stack = new Stack<int>();
                //DSA Activity 2.3 – Laygo, Al Jean
                Console.WriteLine("\nWelcome to my STACK PROGRAM");
                Console.WriteLine("Choose what you want to do");
                Console.WriteLine("1- PUSH");
                Console.WriteLine("2- POP");
                Console.WriteLine("3- SEARCH");
                Console.WriteLine("4- PEEK");
                Console.WriteLine("5- DISPLAY");
                Console.WriteLine("6- COUNT");
                Console.WriteLine("7- EXIT");
                int choices = int.Parse(Console.ReadLine());

                switch (choices)
                {
                    case 1:
                        {
                            push(stack);
                            break;
                        }
                    case 2:
                        {
                            Console.Write("Enter number of items to pop: ");
                            if (int.TryParse(Console.ReadLine(), out int popCount))
                            {
                                Pop(stack, popCount);
                            }
                            else
                            {
                                Console.WriteLine("Invalid number.");
                            }
                            break;
                        }
                    case 3:
                        {
                            Search(stack);
                            break;
                        }
                    case 4:
                        {
                            peek(stack); break;
                        }
                    case 5:
                        {
                            Display(stack);
                            break;
                        }
                    case 6:
                        {
                            Count(stack);
                            break;
                        }
                    case 7:
                        {
                            return;
                        }
                }
            }
        }
        private static void push(Stack<int> stack)
        {
            Console.WriteLine("Enter new data to push");
            int push = int.Parse(Console.ReadLine());
            stack.Push(push);
            Console.WriteLine("New data has been added");
        }
        private static void Pop(Stack<int> stack, int popcount)
        {
            if (stack.Count >= popcount)
                for (int i = 0; i < popcount; i++)
                {
                    stack.Pop();
                    Console.WriteLine($"Pop accepted: {stack.Pop()}");
                }
            else
            {
                Console.WriteLine("not enough item to pop");
            }


        }
        private static void peek(Stack<int> stack)
        {
            if (stack.Count > 0)
            {
                Console.WriteLine($"Top of stack: {stack.Peek()}");
            }
            else
            {
                Console.WriteLine("Stack empty");
            }
        }



        private static void Display(Stack<int> stack)
        {
            if (stack.Count > 0)
            {
                foreach (var item in stack)
                {
                    Console.WriteLine($"{item}");
                }
            }
            else
            {
                Console.WriteLine("Cannot be empty"); ;
            }
        }

        private static void Count(Stack<int> stack)
        {
            if (stack.Count > 0)
            {
                stack.Count();
                Console.WriteLine($"{stack.Count()}");
            }
            else
            {
                Console.WriteLine("Cannot be empty"); ;
            }

        }
        private static void Search(Stack<int> stack)
        {
            Console.Write("Enter value to search: ");
            if (int.TryParse(Console.ReadLine(), out int searchValue))
            {
                if (stack.Contains(searchValue))
                    Console.WriteLine($"{searchValue} is in the stack.");
                else
                    Console.WriteLine($"{searchValue} not found.");
            }
            else
            {
                Console.WriteLine("Invalid input.");
            }
        }

    }

}








