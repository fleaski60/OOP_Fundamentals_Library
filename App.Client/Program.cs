using OOP_Fundamentals_Library;

var dev = new Employee("John", 25, 35000) { Position = "Senior" };
var manager = new Manager("Maria", 40, 71390, "Electric");
var client = new Customer { Name = "John", Age = 30 };

manager.AddTeamMember(dev);

var payroll = new PayrollSystem();
payroll.ProcessSalary(dev);
payroll.ProcessSalary(manager);

ReportService.GenerateReport(dev);
ReportService.GenerateReport(manager);
ReportService.GenerateReport(client);

Console.WriteLine("\nвсе иссправлено");
Console.ReadKey();