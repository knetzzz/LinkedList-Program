using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //DSA Activity 2.2 - Kenneth Kyle S. Pira

            LinkedList<int> list = new LinkedList<int>();
            string again;

            do
            {
                Console.WriteLine("\nWelcome to my LINKEDLIST PROGRAM");
                Console.WriteLine("Choose what you want to do?");
                Console.WriteLine("1 - TRAVERSE");
                Console.WriteLine("2 - APPEND");
                Console.WriteLine("3 - PREPEND");
                Console.WriteLine("4 - INSERT");
                Console.WriteLine("5 - DELETE");
                Console.WriteLine("6 - COUNT");
                Console.WriteLine("7 - EXIT");
                Console.Write("Enter code: ");

                int choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    if (list.Count == 0)
                        Console.WriteLine("List is empty.");
                    else
                    {
                        Console.Write("List items: ");
                        foreach (int item in list)
                            Console.Write(item + " ");
                        Console.WriteLine();
                    }
                }
                else if (choice == 2)
                {
                    Console.Write("Enter new data to append: ");
                    int data = int.Parse(Console.ReadLine());
                    list.AddLast(data);
                    Console.WriteLine("New data has been added!");
                }
                else if (choice == 3)
                {
                    Console.Write("Enter new data to prepend: ");
                    int data = int.Parse(Console.ReadLine());
                    list.AddFirst(data);
                    Console.WriteLine("New data has been added at the beginning!");
                }
                else if (choice == 4)
                {
                    if (list.Count == 0)
                        Console.WriteLine("List is empty.");
                    else
                    {
                        Console.WriteLine("1 - BEFORE");
                        Console.WriteLine("2 - AFTER");
                        Console.Write("Enter your choice: ");
                        int option = int.Parse(Console.ReadLine());

                        Console.Write("Enter item to be  search: ");
                        int search = int.Parse(Console.ReadLine());
                        LinkedListNode<int> node = list.Find(search);

                        if (node == null)
                            Console.WriteLine("Item not found!");
                        else
                        {
                            Console.Write("Enter item to be inserted: ");
                            int newItem = int.Parse(Console.ReadLine());

                            if (option == 1)
                                list.AddBefore(node, newItem);
                            else if (option == 2)
                                list.AddAfter(node, newItem);

                            Console.WriteLine("New data has been inserted!");
                        }
                    }
                }
                else if (choice == 5)
                {
                    if (list.Count == 0)
                        Console.WriteLine("List is empty.");
                    else
                    {
                        Console.Write("Enter data to delete: ");
                        int data = int.Parse(Console.ReadLine());
                        if (list.Remove(data))
                            Console.WriteLine("Data has been deleted!");
                        else
                            Console.WriteLine("Data not found!");
                    }
                }
                else if (choice == 6)
                {
                    Console.WriteLine("Number of items in list: " + list.Count);
                }
                else if (choice == 7)
                {
                    Console.WriteLine("Exiting program...");
                }
                else
                {
                    Console.WriteLine("Invalid input. Try again.");
                }
                Console.Write("\nDo you want to continue? (Y/N): ");
                again = Console.ReadLine();

            } while (again.ToUpper() == "Y");

            Console.WriteLine("Program ended. Goodbye!");
        }
    }
}