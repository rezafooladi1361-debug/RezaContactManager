
Console.WriteLine("================================");
Console.WriteLine("      REZA CONTACT MANAGER     ");
Console.WriteLine("================================");

Console.WriteLine("1. Add Contact");
Console.WriteLine("2. View Contacts");
Console.WriteLine("3. Search Contact");
Console.WriteLine("4. Delete Contact");
Console.WriteLine("5. Exit");

Console.WriteLine("--------------------------------");
Console.Write("Please select an option: ");

string choice = Console.ReadLine() ?? "";

Console.WriteLine("You selected: " + choice);

Console.WriteLine("--------------------------------");
Console.WriteLine("About My Project");
Console.WriteLine("Project Name: RezaContactManager");
Console.WriteLine("Language: C#");
Console.WriteLine("Version: 1.0");
Console.WriteLine("--------------------------------");

Console.WriteLine();
Console.WriteLine("Add New Contact");

Console.Write("Enter contact name: ");
string name = Console.ReadLine() ?? "";

Console.Write("Enter phone number: ");
string phone = Console.ReadLine() ?? "";

Console.WriteLine();
Console.WriteLine("Contact Information:");
Console.WriteLine("Name: " + name);
Console.WriteLine("Phone: " + phone);

Console.ReadKey();
