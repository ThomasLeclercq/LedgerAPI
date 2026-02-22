namespace LedgerAPI.Models.DTO
{
    public class CurrencyDTO
    {
        public int Id { get; set; }
        public required string Code { get; set; }
        public required string Symbol { get; set; }
    }
}
