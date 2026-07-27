using System;

namespace ClaimPreparationApp
{
    public class ClaimItem
    {
        public string Description { get; set; } // Description of the claim item
        public double Hours { get; set; } // Number of hours worked on the claim item
        public double HourlyRate { get; set; } // Hourly rate for the claim item
        public double Amount => Hours * HourlyRate; // Total amount for the claim item

        public ClaimItem(string description, double hours, double hourlyRate)
        {
            Description = description; // Set the description of the claim item
            Hours = hours; // Set the number of hours worked on the claim item
            HourlyRate = hourlyRate; // Set the hourly rate for the claim item
        }

        public static ClaimItem operator +(ClaimItem a, ClaimItem b)
        {
            return new ClaimItem( // Create a new ClaimItem that combines the two claim items
                $"{a.Description} + {b.Description}",
                a.Hours + b.Hours,
                (a.Amount + b.Amount) / (a.Hours + b.Hours)
            ); // Calculate the combined hourly rate based on the total amount and total hours
        }

        public override string ToString() // Override the ToString method to provide a string representation of the claim item
        {
            return $"{Description}: {Hours} hrs @ {HourlyRate:C}/hr = {Amount:C}"; // Format the string to show the description, hours, hourly rate, and total amount
        }
    }
}

