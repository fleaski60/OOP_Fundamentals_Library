namespace OOP_Fundamentals_Library
{
    public class ReportService
    {
        public static void GenerateReport(Person person)
        {
            Console.WriteLine("\nОтчет");
            person.PrintInfo(); // Вызовется нужная версия метода

            if (person is Employee emp)
            {
                Console.WriteLine($"Финансовые показатели: Зарплата {emp.Salary:C}");
            }
        }
    }
}