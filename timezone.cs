using System;
using System.Collections.Generic;

namespace EmployeeTimeSystem
{
    // 1. ABSTRACTION: Abstract class for math logic (as per PPT)
    public abstract class WorkCalculator
    {
        public abstract double CalculateHours(DateTime start, DateTime end);
        public abstract string GenerateWorkNote(double actualHours);
    }

    // 2. INHERITANCE: Office handles location and inherits math traits
    public class Office : WorkCalculator
    {
        // 3. ENCAPSULATION: Private field with a public Property
        private string _location;
        public string Location 
        { 
            get { return _location; }
            private set { _location = value; } 
        }

        public Office(string location)
        {
            _location = location;
        }

        // Implementation of the math methods
        public override double CalculateHours(DateTime start, DateTime end)
        {
            return (end - start).TotalHours;
        }

        public override string GenerateWorkNote(double actualHours)
        {
            const double StandardHours = 9.0;
            if (actualHours == StandardHours) return "";
            
            if (actualHours < StandardHours)
            {
                double remaining = StandardHours - actualHours;
                return $"Early Out. Hours left: {remaining:F0} hours";
            }
            
            double extended = actualHours - StandardHours;
            return $"Overtime. Hours extended: {extended:F0} hours";
        }

        public DateTime GetLocalTime()
        {
            string zoneId = Location.ToLower() switch
            {
                "philippines" => "Singapore Standard Time",
                "india" => "India Standard Time",
                "united states" => "Eastern Standard Time",
                _ => "UTC"
            };
            
            try {
                TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(zoneId);
                return TimeZoneInfo.ConvertTime(DateTime.Now, zone);
            } catch {
                return DateTime.Now;
            }
        }
    }

    class Program
    {
        // The Dictionary required by your instructions
        static Dictionary<string, string> EmployeeRecord = new Dictionary<string, string>();

        static void Main(string[] args)
        {
            // INPUT
            Console.Write("Employee Number: ");
            string empNum = Console.ReadLine();

            Console.Write("Employee Name: ");
            string empName = Console.ReadLine();

            Console.Write("Which office are you located? (Philippines, United States, India): ");
            string locInput = Console.ReadLine();

            // LOGIC
            Office currentOffice = new Office(locInput);
            DateTime timeIn = currentOffice.GetLocalTime();

            // SAVING TO DICTIONARY
            EmployeeRecord["Employee Number"] = empNum;
            EmployeeRecord["Employee Name"] = empName;
            EmployeeRecord["Office Location"] = currentOffice.Location;
            EmployeeRecord["Time In Date"] = timeIn.ToString("MM/dd/yy"); 
            EmployeeRecord["Time In Time"] = timeIn.ToString("hh:mm:ss tt");

            // OUTPUT
            Console.WriteLine("\nYou clocked in at:");
            Console.WriteLine($"Date: {EmployeeRecord["Time In Date"]}");
            Console.WriteLine($"Time: {EmployeeRecord["Time In Time"]}");

            Console.WriteLine("\nEmployee Log:");
            Console.WriteLine($"Name: {EmployeeRecord["Employee Name"]}");
            Console.WriteLine($"Location: {EmployeeRecord["Office Location"]}");
            Console.WriteLine($"Time-In: {EmployeeRecord["Time In Date"]} {EmployeeRecord["Time In Time"]}");
        }
    }
}