using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlTypes;

namespace LedgerAPI.Models.DTO
{
    public class EntityDTO
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required DateOnly DateCreated { get; set; }
    }
}
