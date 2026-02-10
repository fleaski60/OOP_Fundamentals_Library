using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Fundamentals_Library
{
    public abstract class Person
    {
        public string Name { get; set; } = string.Empty;

        private int _age;
        public int Age
        {
            get => _age;
            set => _age = value < 0 ? 0 : value;
        }

        public abstract void PrintInfo();
    }
}
