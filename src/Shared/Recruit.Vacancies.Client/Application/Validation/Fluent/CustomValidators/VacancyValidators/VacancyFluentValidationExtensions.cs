using System;
using Esfa.Recruit.Vacancies.Client.Application.Providers;
using Esfa.Recruit.Vacancies.Client.Domain.Entities;
using Esfa.Recruit.Vacancies.Client.Domain.Extensions;
using Esfa.Recruit.Vacancies.Client.Domain.Models;
using Esfa.Recruit.Vacancies.Client.Infrastructure.Services.Locations;
using Esfa.Recruit.Vacancies.Client.Infrastructure.Services.ProviderRelationship;
using FluentValidation;
using FluentValidation.Results;
using SFA.DAS.VacancyServices.Wage;
using WageType = SFA.DAS.VacancyServices.Wage.WageType;

namespace Esfa.Recruit.Vacancies.Client.Application.Validation.Fluent.CustomValidators.VacancyValidators;

internal static class VacancyFluentValidationExtensions
{
    internal static IRuleBuilderInitial<Vacancy, Vacancy> ClosingDateMustBeLessThanStartDate(
        this IRuleBuilder<Vacancy, Vacancy> ruleBuilder)
    {
        return (IRuleBuilderInitial<Vacancy, Vacancy>)ruleBuilder.Custom((vacancy, context) =>
        {
            var startDate = vacancy.StartDate?.Date;
            var closingDate = vacancy.ClosingDate?.Date;

            if (startDate is null || closingDate is null)
                return;

            if (startDate <= closingDate)
            {
                context.AddFailure(new ValidationFailure(string.Empty, string.Empty)
                {
                    ErrorCode = "24",
                    CustomState = VacancyRuleSet.StartDateEndDate
                });
            }
        });
    }

    internal static IRuleBuilderInitial<Vacancy, Vacancy> FixedWageMustBeGreaterThanApprenticeshipMinimumWage(this IRuleBuilder<Vacancy, Vacancy> ruleBuilder, IMinimumWageProvider minimumWageService)
    {
        return (IRuleBuilderInitial<Vacancy, Vacancy>)ruleBuilder.Custom((vacancy, context) =>
        {
            var wagePeriod = minimumWageService.GetWagePeriod(vacancy.StartDate.Value);

            if (vacancy.Wage.FixedWageYearlyAmount == null || vacancy.Wage.FixedWageYearlyAmount / 52 / vacancy.Wage.WeeklyHours < wagePeriod.ApprenticeshipMinimumWage)
            {
                var minimumYearlyWageForApprentices = WagePresenter.GetDisplayText(WageType.ApprenticeshipMinimum, WageUnit.Annually, new WageDetails
                {
                    HoursPerWeek = vacancy.Wage.WeeklyHours,
                    StartDate = vacancy.StartDate.Value
                }).AsWholeMoneyAmount();

                var errorMessage = (vacancy.Status == VacancyStatus.Live) ?
                    $"National Minimum Wage is changing from {wagePeriod.ValidFrom:d MMM yyyy}. So the fixed wage you entered before will no longer be valid. Change the date to before {wagePeriod.ValidFrom:d MMM yyyy} or to change the wage, create a new vacancy" :
                    $"Yearly wage must be at least {minimumYearlyWageForApprentices}";

                var failure = new ValidationFailure(string.Empty, errorMessage)
                {
                    ErrorCode = "49",
                    CustomState = VacancyRuleSet.MinimumWage,
                    PropertyName = $"{nameof(Wage)}.{nameof(Wage.FixedWageYearlyAmount)}"  
                };
                context.AddFailure(failure);
            }
        });
    }

    internal static IRuleBuilderInitial<Vacancy, Vacancy> TrainingMustBeActiveForCurrentDate(
        this IRuleBuilder<Vacancy, Vacancy> ruleBuilder,
        IApprenticeshipProgrammeProvider apprenticeshipProgrammesProvider,
        ITimeProvider timeProvider)
    {
        return (IRuleBuilderInitial<Vacancy, Vacancy>)ruleBuilder.CustomAsync(async (vacancy, context, _) =>
        {
            var matchingProgramme = await apprenticeshipProgrammesProvider.GetApprenticeshipProgrammeAsync(vacancy.ProgrammeId);

            if (matchingProgramme is null || matchingProgramme.IsActive is false)
            {
                var failure = new ValidationFailure("Training", "Enter a valid training course")
                {
                    ErrorCode = ErrorCodes.TrainingNotExist,
                    CustomState = VacancyRuleSet.TrainingProgramme,
                    PropertyName = "Training",
                };
                context.AddFailure(failure);
            }
                
            if (matchingProgramme == null || (matchingProgramme.LastDateStarts != null && matchingProgramme.LastDateStarts < timeProvider.Now.Date) ||
                (matchingProgramme.EffectiveTo != null && matchingProgramme.EffectiveTo < timeProvider.Now.Date))
            {
                var failure = new ValidationFailure("Training", "Enter a valid training course")
                {
                    ErrorCode = ErrorCodes.TrainingNotExist,
                    CustomState = VacancyRuleSet.TrainingProgramme,
                    PropertyName = "Training",
                };
                context.AddFailure(failure);
            }
        });
    }

    internal static IRuleBuilderInitial<Vacancy, Vacancy> TrainingMustBeActiveForStartDate(
        this IRuleBuilder<Vacancy, Vacancy> ruleBuilder,
        IApprenticeshipProgrammeProvider apprenticeshipProgrammesProvider)
    {
        return (IRuleBuilderInitial<Vacancy, Vacancy>)ruleBuilder.CustomAsync(async (vacancy, context, _) =>
        {
            var matchingProgramme = await apprenticeshipProgrammesProvider
                .GetApprenticeshipProgrammeAsync(vacancy.ProgrammeId);

            if (matchingProgramme == null)
            {
                context.AddFailure(new ValidationFailure("Training", $"Training programme {vacancy.ProgrammeId} does not exist")
                {
                    ErrorCode = ErrorCodes.TrainingNotExist,
                    CustomState = VacancyRuleSet.TrainingProgramme,
                    PropertyName = "Training"
                });
                return;
            }

            var expiryDate = GetProgrammeExpiryDate(matchingProgramme);

            if (expiryDate != null && expiryDate < vacancy.StartDate)
            {
                context.AddFailure(new ValidationFailure(string.Empty,
                    $"Start date must be on or before {expiryDate.Value.AsGdsDate()} as this is the last day for new starters for the training course you have selected. If you don't want to change the start date, you can change the training course")
                {
                    ErrorCode = ErrorCodes.TrainingExpiryDate,
                    CustomState = VacancyRuleSet.TrainingExpiryDate,
                    PropertyName = nameof(Vacancy.StartDate)
                });
            }
        });
    }

    private static DateTime? GetProgrammeExpiryDate(IApprenticeshipProgramme programme)
    {
        if (programme.LastDateStarts.HasValue && programme.EffectiveTo.HasValue)
            return programme.LastDateStarts.Value < programme.EffectiveTo.Value
                ? programme.LastDateStarts.Value
                : programme.EffectiveTo.Value;

        return programme.LastDateStarts ?? programme.EffectiveTo;
    }

    internal static IRuleBuilderInitial<TrainingProvider, TrainingProvider> TrainingProviderMustExistInRoatp(this IRuleBuilder<TrainingProvider, TrainingProvider> ruleBuilder, ITrainingProviderSummaryProvider trainingProviderSummaryProvider)
    {
        return (IRuleBuilderInitial<TrainingProvider, TrainingProvider>)ruleBuilder.CustomAsync(async (trainingProvider, context, cancellationToken) =>
        {
            var trainingProviderSummary = await trainingProviderSummaryProvider.GetAsync(trainingProvider.Ukprn!.Value);
            if (trainingProvider.Ukprn.HasValue && trainingProviderSummary == null)
            {
                context.AddFailure(new ValidationFailure(nameof(Vacancy.TrainingProvider), "The UKPRN is not valid or the associated provider is not active")
                {
                    ErrorCode = ErrorCodes.TrainingProviderMustExist,
                    CustomState = VacancyRuleSet.TrainingProvider
                });
            }

            if (trainingProviderSummary is not { IsTrainingProviderMainOrEmployerProfile: true })
            {
                context.AddFailure(new ValidationFailure(nameof(Vacancy.TrainingProvider), "UKPRN of a training provider must be registered to deliver apprenticeship training")
                {
                    ErrorCode = ErrorCodes.TrainingProviderMustBeMainOrEmployerProfile,
                    CustomState = VacancyRuleSet.TrainingProvider
                });
            }
                
        });
    }

    internal static IRuleBuilderInitial<Vacancy, Vacancy> TrainingProviderVacancyMustHaveEmployerPermission(this IRuleBuilder<Vacancy, Vacancy> ruleBuilder,
        IProviderRelationshipsService providerRelationshipService)
    {
        return (IRuleBuilderInitial<Vacancy, Vacancy>)ruleBuilder.CustomAsync(async (vacancy, context, _) =>
        {
            if (vacancy.OwnerType != OwnerType.Provider)
                return;

            if (vacancy.TrainingProvider?.Ukprn is not { } ukprn)
            {
                context.AddFailure(ProviderPermissionFailure());
                return;
            }

            var hasPermission = await providerRelationshipService
                .HasProviderGotEmployersPermissionAsync(
                    ukprn,
                    vacancy.EmployerAccountId,
                    vacancy.AccountLegalEntityPublicHashedId,
                    OperationType.Recruitment);

            if (!hasPermission)
                context.AddFailure(ProviderPermissionFailure());
        });
    }

    private static ValidationFailure ProviderPermissionFailure() =>
        new("Provider", "Training provider does not have permission to create vacancies for this employer")
        {
            ErrorCode = ErrorCodes.TrainingProviderMustHaveEmployerPermission,
            CustomState = VacancyRuleSet.TrainingProvider
        };

    internal static IRuleBuilderInitial<Vacancy, Vacancy> EmployerLocationMustBeInEngland(this IRuleBuilder<Vacancy, Vacancy> ruleBuilder, ILocationsService locationsService) =>
        (IRuleBuilderInitial<Vacancy, Vacancy>)ruleBuilder.CustomAsync(async (vacancy, context, _) =>
        {
            if (vacancy?.EmployerLocations == null || vacancy.EmployerLocations.Count == 0)
                return;

            var (message, errorCode) = vacancy.EmployerLocationOption switch
            {
                AvailableWhere.OneLocation => (
                    "Location must be in England. Your apprenticeship must be in England to advertise it on this service",
                    VacancyValidationErrorCodes.AddressCountryNotInEngland),

                AvailableWhere.MultipleLocations => (
                    "All locations must be in England. Your apprenticeship must be in England to advertise it on this service",
                    $"Multiple-{VacancyValidationErrorCodes.AddressCountryNotInEngland}"),

                _ => ("Location must be in England. Your apprenticeship must be in England to advertise it on this service",
                    VacancyValidationErrorCodes.AddressCountryNotInEngland)
            };

            foreach (var address in vacancy.EmployerLocations)
            {
                if (await locationsService.IsPostcodeInEnglandAsync(address.Postcode) == false)
                {
                    context.AddFailure(new ValidationFailure(nameof(Vacancy.EmployerLocations), message)
                    {
                        ErrorCode = errorCode,
                        CustomState = VacancyRuleSet.EmployerLocationOutOfArea
                    });
                }
            }
        });

    internal static IRuleBuilderOptions<Vacancy, T> RunCondition<T>(this IRuleBuilderOptions<Vacancy, T> context, VacancyRuleSet condition)
    {
        return context.Configure(c => c.ApplyCondition(x => x.CanRunValidator(condition)));
    }

    internal static IRuleBuilderInitial<Vacancy, T> RunCondition<T>(this IRuleBuilderInitial<Vacancy, T> context, VacancyRuleSet condition)
    {
        return context.Configure(c => c.ApplyCondition(x => x.CanRunValidator(condition)));
    }

    private static bool CanRunValidator<T>(this ValidationContext<T> context, VacancyRuleSet validationToCheck)
    {
        var validationsToRun = (VacancyRuleSet)context.RootContextData[ValidationConstants.ValidationsRulesKey];

        return (validationsToRun & validationToCheck) > 0;
    }
}