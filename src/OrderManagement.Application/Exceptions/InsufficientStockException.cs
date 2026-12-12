using System.Net;

namespace OrderManagement.Application.Exceptions;

/// <summary>409 — stok produk tidak mencukupi.</summary>
public class InsufficientStockException : AppException
{
    public string ErrorCode => "INSUFFICIENT_STOCK";
    public Guid ProductId { get; }
    public string ProductName { get; } = string.Empty;
    public int Available { get; }
    public int Requested { get; }

    public InsufficientStockException(Guid productId, string productName, int available, int requested)
        : base(
            (int)HttpStatusCode.Conflict,
            $"Stok produk '{productName}' tidak mencukupi. Tersedia: {available}, diminta: {requested}.")
    {
        ProductId   = productId;
        ProductName = productName;
        Available   = available;
        Requested   = requested;
    }
}
