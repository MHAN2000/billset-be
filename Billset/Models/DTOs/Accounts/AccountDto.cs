namespace Billset.Models.DTOs.Accounts
{
    public class AccountDto
    {
        public Guid Id { get; set;}
        public required string Name { get; set;}
        public required DateTime CreatedAt { get; set;}
    }
}
