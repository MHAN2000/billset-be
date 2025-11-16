using System.ComponentModel.DataAnnotations;

namespace Billset.Models.DTOs.Transactions
{
    public class CreateTransactionDto
    {
        [Required]
        [MinLength(3)]
        public required string Title { get; set; }
        [Required]
        public required string Description { get; set; }
        [Required]
        public Guid CategoryId { get; set; }
        [Required]
        public required DateOnly Date { get; set; }
        [Required]
        public required double Amount { get; set; }
        [Required]
        [MaxLength(2)]
        public required string Type { get; set; }
        [Required]
        [MaxLength(7)]
        public required string Repeat { get; set; }
        [Required]
        public Guid AccountId { get; set; }
    }
}
