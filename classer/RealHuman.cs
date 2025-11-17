using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classer
{
    internal class account
    {
        public string name;
        public int age;
        public string balance;

        public account(string newName, string balance, int age = 0)
        {
            name = newName;
            this.balance = balance;
            this.age = age;

        }

        public account()
        {
            name = "No name";
            balance = "0";
            age = 0;
        }
        
    }

}
