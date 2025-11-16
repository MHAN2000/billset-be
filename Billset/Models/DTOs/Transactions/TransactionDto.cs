using Billset.Models.DTOs.Accounts;
using Billset.Models.DTOs.Categories;

namespace Billset.Models.DTOs.Transaction
{
    public class TransactionDto
    {
        public Guid Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public required CategoryDto Category { get; set; }
        public DateOnly Date { get; set; }
        public required double Amount { get; set; }
        public required string Type { get; set; }
        public required string Repeat { get; set; }
        public required AccountDto Account { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
