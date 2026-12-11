using System.Net;

namespace OrderManagement.Infrastructure.Exceptions
{
    /// <summary>
    /// 409 — stok produk tidak mencukupi untuk memenuhi order.
    /// </summary>
    public class InsufficientStockException : AppException
    {
        public string ErrorCode => "INSUFFICIENT_STOCK";
        public Guid ProductId { get; }
        public string ProductName { get; } = string.Empty;
        public int Available { get; }
        public int Requested { get; }

        public InsufficientStockException(string message = "Insufficient stock.")
            : base(
                (int)HttpStatusCode.Conflict,
                message)
        {
        }

        public InsufficientStockException(Guid productId, string productName, int available, int requested)
            : base(
                (int)HttpStatusCode.Conflict,
                $"Stok produk '{productName}' tidak mencukupi. Tersedia: {available}, diminta: {requested}.")
        {
        }
    }
}
