using System;
using System.Collections.Generic;

namespace OfficeTracker
{
    public class EmployeeLog
    {
        public string Number { get; set; }
        public string FullName { get; set; }
        public string Office { get; set; }
        public DateTime InTime { get; set; }
        public DateTime OutTime { get; set; }
        public double TotalHours { get; set; }
        public string Remarks { get; set; }
    }

    public abstract class TimeCalculator
    {
        public abstract double Calculate(DateTime start, DateTime end);
        public abstract string Evaluate(double hrs);
    }

    public class WorkAnalyzer : TimeCalculator
    {
        private const double RequiredHours = 9.0;

        public override double Calculate(DateTime start, DateTime end)
        {
            double hrs = (end - start).TotalHours;
            return Math.Round(hrs, 2);
        }

        public override string Evaluate(double hrs)
        {
            if (hrs < RequiredHours)
                return $"Early Out. Hours left: {Math.Round(RequiredHours - hrs, 2)} hours";

            if (hrs > RequiredHours)
                return $"Overtime. Hours extended: {Math.Round(hrs - RequiredHours, 2)} hours";

            return "";
        }
    }

    class Program
    {
        static Dictionary<string, EmployeeLog> logs = new Dictionary<string, EmployeeLog>();
        static WorkAnalyzer analyzer = new WorkAnalyzer();

        static void Main()
        {
            Console.WriteLine("--- Office Attendance Terminal ---");

            Console.Write("Enter Employee Number: ");
            string id = Console.ReadLine();

            Console.Write("Enter Employee Name: ");
            string name = Console.ReadLine();

            string office = AskLocation();

            DateTime timeIn = GetLocalTime(office);
            Console.WriteLine($"\nYou clocked in at: {timeIn:MM/dd/yy hh:mm:ss tt}");

            EmployeeLog log = new EmployeeLog
            {
                Number = id,
                FullName = name,
                Office = office,
                InTime = timeIn
            };

            Console.WriteLine("\n--- Processing Time-Out Simulation ---");

            double workedHours = AskHours();

            log.OutTime = log.InTime.AddHours(workedHours);
            log.TotalHours = analyzer.Calculate(log.InTime, log.OutTime);
            log.Remarks = analyzer.Evaluate(log.TotalHours);

            logs[id] = log;

            ShowSummary(log);

            Console.WriteLine("\nPress any key to close...");
            Console.ReadKey();
        }

        static string AskLocation()
        {
            while (true)
            {
                Console.Write("Office Location (Philippines, United States, India): ");
                string input = Console.ReadLine();

                if (input.Equals("Philippines", StringComparison.OrdinalIgnoreCase) ||
                    input.Equals("United States", StringComparison.OrdinalIgnoreCase) ||
                    input.Equals("India", StringComparison.OrdinalIgnoreCase))
                {
                    return input;
                }

                Console.WriteLine("Invalid location. Try again.");
            }
        }

        static double AskHours()
        {
            while (true)
            {
                Console.Write("How many hours did you work? ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out double hrs) && hrs >= 0)
                    return hrs;

                Console.WriteLine("Invalid input. Enter a valid number.");
            }
        }

        static void ShowSummary(EmployeeLog log)
        {
            Console.WriteLine("\n--- Employee Log Summary ---");
            Console.WriteLine($"Employee: {log.FullName} ({log.Number})");
            Console.WriteLine($"Location: {log.Office}");
            Console.WriteLine($"Time-In: {log.InTime:MM/dd/yy hh:mm:ss tt}");
            Console.WriteLine($"Time-Out: {log.OutTime:MM/dd/yy hh:mm:ss tt}");
            Console.WriteLine($"Total: {log.TotalHours} hrs");
            Console.WriteLine($"Note: {log.Remarks}");
        }

        static DateTime GetLocalTime(string location)
        {
            string tz = location switch
            {
                var x when x.Equals("Philippines", StringComparison.OrdinalIgnoreCase)
                    => "Singapore Standard Time",

                var x when x.Equals("United States", StringComparison.OrdinalIgnoreCase)
                    => "Eastern Standard Time",

                var x when x.Equals("India", StringComparison.OrdinalIgnoreCase)
                    => "India Standard Time",

                _ => "UTC"
            };

            try
            {
                TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(tz);
                return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone);
            }
            catch
            {
                return DateTime.Now;
            }
        }
    }
}