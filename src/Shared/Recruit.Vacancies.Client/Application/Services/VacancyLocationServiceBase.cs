using System.Threading.Tasks;
using Esfa.Recruit.Vacancies.Client.Domain.Entities;
using Esfa.Recruit.Vacancies.Client.Infrastructure.Services.Locations;
using Microsoft.Extensions.Logging;

namespace Esfa.Recruit.Vacancies.Client.Application.Services;

public abstract class VacancyLocationServiceBase<T>(ILogger<T> logger,
    ILocationsService locationsService)
{
    protected async Task<Address> EnrichAddressWithGeoData(Address address)
    {
        if (address is null || string.IsNullOrEmpty(address.Postcode) || address.HasGeocode)
            return address;

        logger.LogInformation("Enriching address with geo data for postcode: {Postcode}", address.Postcode);

        var postcodeData = await locationsService.GetPostcodeDataAsync(address.Postcode);

        if (postcodeData is null)
            return address;

        address.Latitude = postcodeData.Latitude;
        address.Longitude = postcodeData.Longitude;
        address.Country = postcodeData.Country;

        return address;
    }
}