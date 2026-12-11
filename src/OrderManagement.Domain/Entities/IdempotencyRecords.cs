using OrderManagement.Shared.Enums;

namespace OrderManagement.Domain.Entities
{
    public class IdempotencyRecords : BaseEntity
    {
        public string Key { get; set; } = default!;
        public string Endpoint { get; set; } = default!;
        public string RequestHash { get; set; } = default!; // SHA-256 dari payload yang dinormalisasi
        public StatusEnum Status { get; set; } = StatusEnum.InProgress; // InProgress = 0 | Completed = 1
        public int? ResponseStatusCode { get; set; }
        public string? ResponseBody { get; set; }
        public Guid? OrderId { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
