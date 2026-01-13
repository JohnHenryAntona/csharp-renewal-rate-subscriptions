# csharp-renewal-rate-subscriptions

A C# console application that simulates a subscription renewal notification system with tiered discount offers based on expiration proximity.

## Description

This program implements a dynamic subscription management system that:
1. Simulates random subscription expiration dates (0-11 days)
2. Provides timely renewal notifications based on urgency
3. Offers tiered discount incentives to encourage renewal
4. Delivers personalized messaging based on subscription status

The application demonstrates conditional logic, tiered decision-making, and customer engagement strategies commonly used in SaaS and subscription-based services.

## Discount Tiers

The system applies the following discount structure:

| Days Until Expiration | Discount | Message Priority |
|----------------------|----------|------------------|
| 0 days | 0% | **EXPIRED** |
| 1 day | 20% | **URGENT** - Expires tomorrow |
| 2-5 days | 10% | **WARNING** - Expires soon |
| 6-10 days | 0% | **NOTICE** - Expiring soon |
| 11+ days | No message | Active subscription |

## How to Run

```bash
dotnet run
```

## Example Output

### Scenario 1: Urgent Renewal (1 day)
```
Days until subscription expiration: 1
Your subscription expires within a day!
Renew now and save 20%.
```

### Scenario 2: Warning Period (4 days)
```
Days until subscription expiration: 4
Your subscription will expire in 4 days.
Renew now and save 10%.
```

### Scenario 3: Expired (0 days)
```
Days until subscription expiration: 0
Your subscription has expired.
```

### Scenario 4: Reminder (8 days)
```
Days until subscription expiration: 8
Your subscription will expire soon. Renew now!
```

## Concepts Demonstrated

- **Random Number Generation**: Simulating variable subscription states
- **Conditional Logic**: Multi-tier if-else statements for decision making
- **Business Rules**: Implementing discount policies programmatically
- **User Notifications**: Context-aware messaging
- **Variable Scope**: Managing discount percentages across conditions
- **String Interpolation**: Dynamic message formatting

## Business Applications

This pattern is commonly used for:
- Subscription renewal systems (SaaS, streaming services)
- Membership management platforms
- Service expiration notifications
- Dynamic pricing and discount strategies
- Customer retention campaigns
