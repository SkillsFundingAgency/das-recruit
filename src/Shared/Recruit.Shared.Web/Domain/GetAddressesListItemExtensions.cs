using System.Linq;
using Esfa.Recruit.Vacancies.Client.Domain.Entities;

namespace Esfa.Recruit.Shared.Web.Domain;

public static class GetAddressesListItemExtensions
{
    public static string ToShortAddress(this GetAddressesListItem item) =>
        string.Join(", ", new[]
        {
            string.IsNullOrWhiteSpace(item.AddressLine1) ? item.Organisation : item.AddressLine1,
            item.AddressLine2,
        }.Where(x => !string.IsNullOrEmpty(x)));
}