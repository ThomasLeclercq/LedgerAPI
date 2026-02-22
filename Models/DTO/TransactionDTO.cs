namespace LedgerAPI.Models.DTO
{
    public class TransactionDTO
    {
        public int Id { get; set; }
        public Guid UniqueId { get; set; }
        public float Amount { get; set; }
        public string? Description { get; set; }
        public int AccountCreditorId { get; set; }
        public int AccountDebitorId { get; set; }
        public int CurrencyId { get; set; }
        public DateOnly DateCreated { get; set; }
    }
}
