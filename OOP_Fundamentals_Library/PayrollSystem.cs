namespace OOP_Fundamentals_Library
{
    public class PayrollSystem
    {
        public void ProcessSalary(Employee emp)
        {
            decimal bonus = emp.CalculateBonus();
            Console.WriteLine($"Выплаты: Расчет для {emp.Name}. Бонус: {bonus:C}");
            emp.IncreaseSalary(bonus);
        }
    }
}