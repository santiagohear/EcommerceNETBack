using Ecommerce.Domain.Common;

namespace Ecommerce.Domain;

public class Address : BaseDomainModel
{
    public string? Name { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public string? Username { get; set; }
    public string? Country { get; set; }
    //public int CountryId { get; set; }
    //public Country? Country { get; set; }
}