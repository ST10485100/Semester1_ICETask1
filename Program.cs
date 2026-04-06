using System;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace CalculateSalaryICETask1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string Emp_Database = "Ntando Mhlongo, Bongani Mhlongo, Ntandoyenkosi Mhlongo";

            Console.Write("Enter employee name: ");
            string input = Console.ReadLine();

            string[] registeredEmployees = Emp_Database.Split(", ");


            if (registeredEmployees.Contains(input))
            {
                Console.WriteLine("Verified: Name found in Emp_Database.");

                Console.Write("Enter hourly rate: ");
                double rate = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter hours worked: ");
                double hours = Convert.ToDouble(Console.ReadLine());

                //Calculation
                Console.WriteLine($"Salary for {input}: R{rate * hours}");

                double salary = rate * hours;

                //Red for Salary
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{input} Your Salary will be: R{salary:F2} because:");

                //Green for Hours worked
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Hours Worked: {hours}");

                //Blue for Hourly rate
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"Hourly Rate: R{rate:F2}");

                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Error: That name is not registered in our records.");
            }
        }
    }
}
