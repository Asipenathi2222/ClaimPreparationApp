
using System;
using System.IO;

namespace ClaimPreparationApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create the teaching claim item: 12 hours at R350 per hour
            ClaimItem teaching = new ClaimItem("Teaching", 12, 350);

            // Create the administrative claim item: 3 hours at R200 per hour
            ClaimItem admin = new ClaimItem("Administration", 3, 200);

            // Use the overloaded + operator to combine both claim items into one
            ClaimItem combinedClaim = teaching + admin;

            // Define the deduction percentage that will be applied to the combined claim
            double deductionPercentage = 5;

            // Use the extension method to work out the final amount after deduction
            double finalAmount = combinedClaim.ApplyDeduction(deductionPercentage);

            // Anonymous type storing all the values needed for the monthly summary
            var claimSummary = new
            {
                LecturerName = "J. Dlamini",               // lecturer's name
                ClaimMonth = "July 2026",                   // month being claimed for
                TotalHours = combinedClaim.Hours,           // total combined hours
                OriginalAmount = combinedClaim.Amount,      // amount before deduction
                DeductionPercentage = deductionPercentage,  // percentage that was deducted
                FinalAmount = finalAmount                   // amount after deduction
            };

            // Display the two individual claim items first
            Console.WriteLine("=== Individual Claim Items ===");
            Console.WriteLine(teaching); // implicitly calls ToString()
            Console.WriteLine(admin);    // implicitly calls ToString()

            // Display the monthly claim summary, reading each value from the anonymous type
            Console.WriteLine("\n=== Monthly Claim Summary ===");
            Console.WriteLine($"Lecturer Name: {claimSummary.LecturerName}");
            Console.WriteLine($"Claim Month: {claimSummary.ClaimMonth}");
            Console.WriteLine($"Total Hours: {claimSummary.TotalHours}");
            Console.WriteLine($"Original Amount: {claimSummary.OriginalAmount:C}");
            Console.WriteLine($"Deduction Percentage: {claimSummary.DeductionPercentage}%");
            Console.WriteLine($"Final Amount: {claimSummary.FinalAmount:C}");

            
            using StreamWriter writer = new StreamWriter("ClaimSummary.txt"); // Write the same summary values to the text file
            writer.WriteLine("=== Monthly Claim Summary ===");
            writer.WriteLine($"Lecturer Name: {claimSummary.LecturerName}");
            writer.WriteLine($"Claim Month: {claimSummary.ClaimMonth}");
            writer.WriteLine($"Total Hours: {claimSummary.TotalHours}");
            writer.WriteLine($"Original Amount: {claimSummary.OriginalAmount:C}");
            writer.WriteLine($"Deduction Percentage: {claimSummary.DeductionPercentage}%");
            writer.WriteLine($"Final Amount: {claimSummary.FinalAmount:C}");

            // Let the user know the file was written successfully
            Console.WriteLine("\nClaim summary saved to ClaimSummary.txt");

           
        }
    }
}
