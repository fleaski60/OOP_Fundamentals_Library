namespace OOP_Fundamentals_Library
{
    public class Employee : Person
    {
        public decimal Salary { get; protected set; }
        public string Position { get; set; } = "Не указана";

        public Employee(string name, int age, decimal salary)
        {
            Name = name;
            Age = age;
            Salary = salary;
        }

        public override void PrintInfo() =>
            Console.WriteLine($"Уборщик - Имя: {Name}, Возраст: {Age}, Должность: {Position}");

        public virtual void IncreaseSalary(decimal amount)
        {
            if (amount > 0) Salary += amount;
        }

        public virtual decimal CalculateBonus() => Salary * 0.2m; // Базовый бонус 20%
    }
}