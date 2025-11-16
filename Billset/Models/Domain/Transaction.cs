using System.ComponentModel.DataAnnotations;

namespace Billset.Models.Domain
{
    public class Transaction
    {
        public Guid Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public required Guid CategoryId { get; set; }
        public DateOnly Date { get; set; }
        public required double Amount { get; set; }
        [StringLength(2)]
        public required string Type { get; set; }
        [StringLength(7)]
        public required string Repeat { get; set; }
        public required Guid AccountId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; }

        public required Category Category { get; set; }
        public required Account Account { get; set; }
    }
}
