using System.Collections.Generic;
using System.Linq;

namespace Esfa.Recruit.Vacancies.Client.Domain.Entities;

public class GetAddressesListResponse
{
    public IEnumerable<GetAddressesListItem> Addresses { get; set; } = [];
}

public class GetAddressesListItem
{
    public string Organisation { get; set; }
    public string House { get; set; }
    public string Street { get; set; }
    public string PostTown { get; set; }
    public string County { get; set; }
    public string Postcode { get; set; }
    public string Country { get; set; }
    public string AddressLine1 { get; set; }
    public string AddressLine2AndLine3 => string.Join(", ", new[] { AddressLine2, AddressLine3 }.Where(p => !string.IsNullOrEmpty(p)));
    public string AddressLine2 { get; set; }
    public string AddressLine3 { get; set; }
}