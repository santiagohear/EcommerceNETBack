using System.Runtime.Serialization;

namespace Ecommerce.Domain;

public enum OrderStatus
{
    [EnumMember(Value = "Pendiente")]
    Pending,
    [EnumMember(Value = "Pago recibido")]
    Completed,
    [EnumMember(Value = "Producto enviado")]
    Shipped,
    [EnumMember(Value = "Pago con errores")]
    Error
}