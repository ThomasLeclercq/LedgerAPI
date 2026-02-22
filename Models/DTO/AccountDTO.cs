using System.ComponentModel.DataAnnotations.Schema;

namespace LedgerAPI.Models.DTO
{
    public class AccountDTO
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public Guid AccountNumber { get; set; }
        public float Balance { get; set; }
        public required AccountTypeDTO AccountType { get; set; }
        public required EntityDTO Entity { get; set; }
        public required DateOnly DateCreated { get; set; } 
        public required DateOnly DateUpdated { get; set; }
    }
}
