/*
Subscription Renewal Notification System
Simulates a subscription management system that provides tiered renewal notifications
and discount offers based on how close a subscription is to expiration.
Demonstrates conditional logic and business rule implementation.
*/

// Initialize random number generator to simulate varying subscription expiration dates
Random random = new Random();

// Generate a random number of days (0-11) until subscription expires
// 0 = expired, 1-11 = days remaining
int daysUntilExpiration = random.Next(12);

// Initialize discount percentage variable (0% by default, updated based on urgency)
int discountPercentage = 0;

// Display the simulated expiration status to the user
Console.WriteLine($"Days until subscription expiration: {daysUntilExpiration}");

// Check subscription status and apply appropriate messaging and discount tiers
// Tier 1: Subscription has already expired (0 days)
if (daysUntilExpiration == 0)
{
  Console.WriteLine("Your subscription has expired.");
}
// Tier 2: Critical urgency - expires within 1 day (20% discount)
else if (daysUntilExpiration == 1)
{
  discountPercentage = 20;
  Console.WriteLine($"Your subscription expires within a day!");
}
// Tier 3: High urgency - expires within 2-5 days (10% discount)
else if (daysUntilExpiration <= 5)
{
  discountPercentage = 10;
  Console.WriteLine($"Your subscription will expire in {daysUntilExpiration} days.");
}
// Tier 4: Medium urgency - expires within 6-10 days (no discount, but reminder)
else if (daysUntilExpiration <= 10)
{
  Console.WriteLine("Your subscription will expire soon. Renew now!");
}
// Note: If daysUntilExpiration is 11, no message is displayed (subscription is still active)

// Display discount offer if applicable (only shown for tiers with discounts)
if (discountPercentage > 0)
{
    Console.WriteLine($"Renew now and save {discountPercentage}%.");
}

