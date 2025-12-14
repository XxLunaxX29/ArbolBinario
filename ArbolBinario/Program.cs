using ArbolBinario;
using System;

class Program
{
    static void Main(string[] args)
    {
        BinaryTree tree = new BinaryTree();
        int option, value;

        do
        {
            Console.Clear();
            Console.WriteLine("BINARY SEARCH TREE - BASIC OPERATIONS");
            Console.WriteLine("1. Insert");
            Console.WriteLine("2. Search");
            Console.WriteLine("3. Delete");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");

            option = int.Parse(Console.ReadLine());

            switch (option)
            {
                case 1:
                    Console.Write("Enter value to insert: ");
                    value = int.Parse(Console.ReadLine());
                    tree.Insert(value);
                    break;

                case 2:
                    Console.Write("Enter value to search: ");
                    value = int.Parse(Console.ReadLine());
                    Console.WriteLine(
                        tree.Search(value)
                        ? "Value FOUND"
                        : "Value NOT FOUND"
                    );
                    Console.ReadKey();
                    break;

                case 3:
                    Console.Write("Enter value to delete: ");
                    value = int.Parse(Console.ReadLine());
                    tree.Delete(value);
                    break;
            }

        } while (option != 4);
    }
}
