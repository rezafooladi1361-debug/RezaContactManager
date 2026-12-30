
using System;
using System.Collections.Generic;

List<string> names = new List<string>();
List<string> phones = new List<string>();

bool running = true;

while (running)
{
    Console.Clear();

    Console.WriteLine("================================");
    Console.WriteLine("      REZA CONTACT MANAGER");
    Console.WriteLine("================================");

    Console.WriteLine("1. Add Contact");
    Console.WriteLine("2. View Contacts");
    Console.WriteLine("3. Search Contact");
    Console.WriteLine("4. Delete Contact");
    Console.WriteLine("5. Exit");

    Console.WriteLine("--------------------------------");
    Console.Write("Please select an option: ");

    string choice = Console.ReadLine() ?? "";

    if (choice == "1")
    {
        Console.Write("Enter contact name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter phone number: ");
        string phone = Console.ReadLine() ?? "";

        names.Add(name);
        phones.Add(phone);

        Console.WriteLine("Contact added successfully!");
    }
    else if (choice == "2")
    {
        Console.WriteLine("Contact List:");

        for (int i = 0; i < names.Count; i++)
        {
            Console.WriteLine("Name: " + names[i]);
            Console.WriteLine("Phone: " + phones[i]);
            Console.WriteLine("--------------------------------");
        }

        if (names.Count == 0)
        {
            Console.WriteLine("No contacts found.");
        }
    }
    else if (choice == "3")
    {
    }
    else if (choice == "4")
    {
        Console.WriteLine("Delete Contact - Coming Soon!");
    }
    else if (choice == "5")
    {
        Console.WriteLine("Goodbye!");
        running = false;
    }
    else
    {
        Console.WriteLine("Invalid Option!");
    }

    if (running)
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }
}

