using System;

namespace ClaimPreparationApp
{
    // Extension methods must live in a static class
    public static class ClaimItemExtensions
    {
        // Extension method on ClaimItem: applies a percentage deduction to its Amount.
        // The 'this ClaimItem item' parameter is what makes it callable as
        // someClaimItem.ApplyDeduction(5) instead of ClaimItemExtensions.ApplyDeduction(someClaimItem, 5)
        public static double ApplyDeduction(this ClaimItem item, double deductionPercentage)
        {
            // Calculate how much money the deduction percentage represents
            double deductionAmount = item.Amount * (deductionPercentage / 100);

            // Subtract the deduction from the original amount
            double finalAmount = item.Amount - deductionAmount;

            // Return the amount after the deduction has been applied
            return finalAmount;
        }
    }
}