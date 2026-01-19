using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stack
{
    internal class Program
    {
        internal class Stack
        {
            static readonly int max = 1000;
            int top;
            int[] stack = new int[max];

            public Stack()
            {
                top = -1;
            }

            bool isEmpty()
            {
                return (top < 0);
            }

            bool isFull()
            {
                return (top >= max - 1);
            }

            internal bool push(int data)
            {
                if (top >= max)
                {
                    Console.WriteLine("Stack Overflow");
                    return false;
                }
                else
                {
                    stack[++top] = data;
                    return true;
                }
            }

            internal int pop()
            {
                if (top < 0)
                {
                    Console.WriteLine("Stack Underflow");
                    return 0;
                }
                else
                {
                    int value = stack[top--];
                    return value;
                }
            }

            internal string ReverseString(string input)
            {
                char[] charStack = new char[max];
                int charTop = -1;

                foreach (char c in input)
                {
                    charStack[++charTop] = c;
                }

                string reversed = "";

                while (charTop >= 0)
                {
                    reversed += charStack[charTop--];
                }

                return reversed;
            }

            internal void peek()
            {
                if (top < 0)
                {
                    Console.WriteLine("Stack Underflow");
                    return;
                }
                else
                    Console.WriteLine("The top most element of Stack is: {0}", stack[top]);
            }

            internal void PrintStack()
            {
                if (top < 0)
                {
                    Console.WriteLine("Stack Underflow");
                    return;
                }
                else
                {
                    Console.WriteLine("Items in the stack are: ");
                    for (int i = top; i >= 0; i--)
                    {
                        Console.WriteLine(stack[i]);
                    }
                }
            }

            internal int count()
            {
                return top + 1;
            }
            static void Main(string[] args)
            {
                Stack myStack = new Stack();

                myStack.push(10);
                myStack.push(20);
                myStack.push(30);
                myStack.push(40);
                myStack.push(50);

                myStack.PrintStack();
                Console.WriteLine("Number of items in stack: {0}", myStack.count());

                myStack.peek();
                
                Console.WriteLine("Item popped from Stack : {0}", myStack.pop());
                Console.WriteLine("Number of items in stack after pop: {0}", myStack.count());

                myStack.PrintStack();

                string input = "Software";
                string reversed = myStack.ReverseString(input);
                Console.WriteLine("Original String: " + input);
                Console.WriteLine("Reversed String: " + reversed);
            }
        }
    }
}
