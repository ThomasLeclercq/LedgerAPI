namespace LedgerAPI.Models.DTO
{
    public class EntryDTO
    {
        public int Id { get; set; }
        public required string Type { get; set; }
        public float Amount { get; set; }
        public required TransactionDTO Transaction { get; set; }
        public required AccountDTO Account { get; set; }
        public required DateOnly DateCreated { get; set; }
    }
}
