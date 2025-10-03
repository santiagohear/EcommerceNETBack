using System.Runtime.Serialization;

namespace Ecommerce.Domain;

public enum ProductStatus
{
    [EnumMember(Value = "Producto inactivo")]
    Inactive = 0,
    [EnumMember(Value = "Producto activo")]
    Active = 1
}