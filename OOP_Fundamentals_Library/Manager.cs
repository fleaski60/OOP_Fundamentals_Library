namespace OOP_Fundamentals_Library
{
    public class Manager : Employee
    {
        public string Department { get; set; }

        private readonly List<Employee> _team = new();
        public IReadOnlyList<Employee> Team => _team;

        public Manager(string name, int age, decimal salary, string dept)
            : base(name, age, salary)
        {
            Department = dept;
            Position = "Сотруднки";
        }

        public void AddTeamMember(Employee emp) => _team.Add(emp);

        public override void PrintInfo() =>
            Console.WriteLine($"Сотрудник - Имя: {Name}, Отдел: {Department}, Команда: {Team.Count} чел.");

        public override decimal CalculateBonus() => base.CalculateBonus() + (Salary * 0.1m);
    }
}