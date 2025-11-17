using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classer
{
    internal class MyProgram
    {
        public void Run()
        {  
            List<account> account = new List<account>();
            account.Add(new account("Adam", "500sek", 30));
            account.Add(new account("Eva", "1200sek", 25));
            account.Add(new account("Klas", "0sek", 41));
            account.Add(new account("Leif", "-300sek", 55));
            account.Add(new account("Ursulla", "6700sek", 67));


            Console.WriteLine("Bank");
            Console.WriteLine("(1) Show costumers");
            Console.WriteLine("(2) Add costumers");
            Console.WriteLine("(3) Delete costumers");
            Console.WriteLine("(4) Deposit");
            Console.WriteLine("(5) Withdraw");

            string choice = Console.ReadLine();
            




            if (choice == "1")
            {
                Console.WriteLine($"{account1.name} has a balance of {account1.balance}");
                Console.WriteLine($"{account2.name} has a balance of {account2.balance}");
                Console.WriteLine($"{account3.name} has a balance of {account3.balance}");
                Console.WriteLine($"{account4.name} has a balance of {account4.balance}");
                Console.WriteLine($"{account5.name} has a balance of {account5.balance}");
            }
            if (choice == "2")
            {
                Console.WriteLine("Add costumer");
            }
        }
    }
}

