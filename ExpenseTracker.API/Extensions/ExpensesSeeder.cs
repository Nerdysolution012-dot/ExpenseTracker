using ExpenseTracker.API.Data;
using ExpenseTracker.API.Model;

namespace ExpenseTracker.API.Extensions
{
    public static class ExpensesSeeder
    {
        public static async Task SeederAsync(ApplicationDbContext context)
        {
            if (!context.Expenses.Any())
            {
                // Add your seeding logic here
                var expenses = new List<Expense>
                {
                    new Expense
                {
                    Id = Guid.NewGuid(),
                    Title = "Internet Subscription",
                    Amount = 25000,
                    Category = "Utilities",
                    PaymentMethod = "Bank Transfer",
                    ExpenseDate = new DateTime(2026, 5, 17),
                    IsRecurring = true,
                    Description = "Monthly internet payment",
                    CreatedDate = new DateTime(2026, 5, 17),
                    UpdatedDate = new DateTime(2026, 5, 17)
                },
                new Expense
                {
                    Id = Guid.NewGuid(),
                    Title = "Groceries",
                    Amount = 18000,
                    Category = "Food",
                    PaymentMethod = "Cash",
                    ExpenseDate = new DateTime(2026, 5, 16),
                    IsRecurring = false,
                    Description = "Food items for the week",
                    CreatedDate = new DateTime(2026, 5, 16),
                    UpdatedDate = new DateTime(2026, 5, 16)
                },
                new Expense
                {
                    Id = Guid.NewGuid(),
                    Title = "Transport Fare",
                    Amount = 5000,
                    Category = "Transport",
                    PaymentMethod = "Cash",
                    ExpenseDate = new DateTime(2026, 5, 15),
                    IsRecurring = false,
                    Description = "Bus fare for daily movement",
                    CreatedDate = new DateTime(2026, 5, 15),
                    UpdatedDate = new DateTime(2026, 5, 15)
                },
                new Expense
                {
                   Id = Guid.NewGuid(),
                    Title = "Netflix Subscription",
                    Amount = 4500,
                    Category = "Entertainment",
                    PaymentMethod = "Debit Card",
                    ExpenseDate = new DateTime(2026, 5, 14),
                    IsRecurring = true,
                    Description = "Monthly Netflix payment",
                    CreatedDate = new DateTime(2026, 5, 14),
                    UpdatedDate = new DateTime(2026, 5, 14)
                },
                new Expense
                {
                    Id = Guid.NewGuid(),
                    Title = "Office Lunch",
                    Amount = 3500,
                    Category = "Food",
                    PaymentMethod = "Transfer",
                    ExpenseDate = new DateTime(2026, 5, 13),
                    IsRecurring = false,
                    Description = "Lunch during work hours",
                    CreatedDate = new DateTime(2026, 5, 13),
                    UpdatedDate = new DateTime(2026, 5, 13)
                },
                new Expense
                {
                    Id = Guid.NewGuid(),
                    Title = "Electricity Bill",
                    Amount = 30000,
                    Category = "Utilities",
                    PaymentMethod = "Bank Transfer",
                    ExpenseDate = new DateTime(2026, 5, 12),
                    IsRecurring = true,
                    Description = "Monthly electricity payment",
                    CreatedDate = new DateTime(2026, 5, 12),
                    UpdatedDate = new DateTime(2026, 5, 12)
                },
                new Expense
                {
                    Id = Guid.NewGuid(),
                    Title = "Gym Membership",
                    Amount = 15000,
                    Category = "Health",
                    PaymentMethod = "Debit Card",
                    ExpenseDate = new DateTime(2026, 5, 11),
                    IsRecurring = true,
                    Description = "Monthly gym subscription",
                    CreatedDate = new DateTime(2026, 5, 11),
                    UpdatedDate = new DateTime(2026, 5, 11)
                },
                new Expense
                {
                    Id = Guid.NewGuid(),
                    Title = "Phone Recharge",
                    Amount = 7000,
                    Category = "Utilities",
                    PaymentMethod = "Mobile App",
                    ExpenseDate = new DateTime(2026, 5, 10),
                    IsRecurring = false,
                    Description = "Airtime and data recharge",
                    CreatedDate = new DateTime(2026, 5, 10),
                    UpdatedDate = new DateTime(2026, 5, 10)
                },
                new Expense
                {
                    Id = Guid.NewGuid(),
                    Title = "Course Purchase",
                    Amount = 45000,
                    Category = "Education",
                    PaymentMethod = "Debit Card",
                    ExpenseDate = new DateTime(2026, 5, 9),
                    IsRecurring = false,
                    Description = "Online programming course",
                    CreatedDate = new DateTime(2026, 5, 9),
                    UpdatedDate = new DateTime(2026, 5, 9)
                },
                new Expense
                {
                    Id = Guid.NewGuid(),
                    Title = "House Rent Contribution",
                    Amount = 120000,
                    Category = "Housing",
                    PaymentMethod = "Bank Transfer",
                    ExpenseDate = new DateTime(2026, 5, 8),
                    IsRecurring = true,
                    Description = "Monthly rent contribution",
                    CreatedDate = new DateTime(2026, 5, 8),
                    UpdatedDate = new DateTime(2026, 5, 8)
                }
                };

                context.Expenses.AddRange(expenses);
                await context.SaveChangesAsync();

            }
        }
    }
}
