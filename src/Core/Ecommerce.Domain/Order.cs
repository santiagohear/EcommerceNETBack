using System.ComponentModel.DataAnnotations.Schema;
using Ecommerce.Domain.Common;

namespace Ecommerce.Domain;

public class Order : BaseDomainModel
{
    public Order(){ }
    public Order(
        string customerName,
        string username,
        OrderAddress shippingAddress,
        decimal subtotal,
        decimal total,
        decimal taxes,
        decimal shippingFee)
    {
        CustomerName = customerName;
        Username = username;
        ShippingAddress = shippingAddress;
        Subtotal = subtotal;
        Total = total;
        Taxes = taxes;
        ShippingFee = shippingFee;
    }
    public string? CustomerName { get; set; }
    public string? Username { get; set; }
    public OrderAddress? ShippingAddress { get; set; }
    public IReadOnlyList<OrderItem>? OrderItems { get; set; }
    [Column(TypeName = "DECIMAL(10,2)")]
    public decimal Subtotal { get; set; }
    public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;
    [Column(TypeName = "DECIMAL(10,2)")]
    public decimal Total { get; set; }
    [Column(TypeName = "DECIMAL(10,2)")]
    public decimal Taxes { get; set; }
    [Column(TypeName = "DECIMAL(10,2)")]
    public decimal ShippingFee { get; set; }
    public string? PaymentIntentId { get; set; }
    public string? ClientSecret { get; set; }
    public string? StripeApiKey { get; set; }
}