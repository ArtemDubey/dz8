//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using ConsoleApp16.Models;
Account acc1 = new Account("Bob", 1000);
Account acc2 = new Account("Alice", 500);
acc1.Notify += DisplayMessage;
acc2.Notify += DisplayMessage;
acc1.PerekasGroshey(300, acc2); ;
void DisplayMessage(Account sender, AccountEvenAtgs e)
{
    Console.WriteLine(e.Message);
    Console.WriteLine("-------------------------");
}