using System.Collections.Generic;
using System.Threading.Tasks;
using Esfa.Recruit.Provider.Web.Configuration;
using Esfa.Recruit.Provider.Web.Configuration.Routing;
using Esfa.Recruit.Provider.Web.Extensions;
using Esfa.Recruit.Provider.Web.Models.ApplicationReviews;
using Esfa.Recruit.Provider.Web.Orchestrators;
using Esfa.Recruit.Provider.Web.RouteModel;
using Esfa.Recruit.Provider.Web.ViewModels.ApplicationReview;
using Esfa.Recruit.Shared.Web.Extensions;
using Esfa.Recruit.Shared.Web.ViewModels;
using Esfa.Recruit.Vacancies.Client.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Esfa.Recruit.Provider.Web.Controllers;

[Route(RoutePaths.AccountApplicationReviewRoutePath)]
public class ApplicationReviewController(IApplicationReviewOrchestrator orchestrator) : Controller
{
    [HttpGet("", Name = RouteNames.ApplicationReview_Get)]
    public async Task<IActionResult> ApplicationReview(ApplicationReviewRouteModel rm)
    {
        var vm = await orchestrator.GetApplicationReviewViewModelAsync(rm);

        return View(vm.IsFaaV2Application 
            ? ViewNames.ApplicationReviewV2 
            : ViewNames.ApplicationReview, vm);
    }

    [HttpPost("", Name = RouteNames.ApplicationReview_Post)]
    [Authorize(Policy = nameof(PolicyNames.HasContributorOrAbovePermission))]
    public async Task<IActionResult> ApplicationReview(ApplicationReviewEditModel editModel)
    {
        if (!ModelState.IsValid)
            return await ApplicationReviewViewAsync(editModel);

        var routeValues = new { editModel.ApplicationReviewId, editModel.VacancyId, editModel.Ukprn };

        switch (editModel.Outcome.GetValueOrDefault())
        {
            case ApplicationReviewStatus.Shared:
                return RedirectToRoute(RouteNames.ApplicationReviewsToShareConfirmation_Get,
                    new ShareApplicationReviewsRequest
                    {
                        Ukprn = editModel.Ukprn,
                        VacancyId = editModel.VacancyId,
                        ApplicationsToShare = [editModel.ApplicationReviewId]
                    });

            case ApplicationReviewStatus.InReview:
            case ApplicationReviewStatus.Interviewing:
                var statusChangeInfo = await orchestrator.PostApplicationReviewStatusChangeModelAsync(
                    editModel, User.ToVacancyUser());

                TempData[TempDataKeys.ApplicationStatusChangedHeader] = string.Format(
                    InfoMessages.ApplicationStatusChangeBannerHeader,
                    statusChangeInfo.CandidateName,
                    editModel.Outcome.GetDisplayName().ToLowerInvariant());

                return RedirectToRoute(RouteNames.VacancyManage_Get,
                    new { editModel.VacancyId, editModel.Ukprn });

            case ApplicationReviewStatus.Successful:
                StoreEditModel(editModel);
                return RedirectToRoute(RouteNames.ApplicationReviewConfirmation_Get, routeValues);

            case ApplicationReviewStatus.EmployerUnsuccessful:
            case ApplicationReviewStatus.Unsuccessful:
                editModel.Outcome = ApplicationReviewStatus.Unsuccessful;
                StoreEditModel(editModel);
                return RedirectToRoute(RouteNames.ApplicationReviewFeedback_Get, routeValues);

            default: // New, EmployerInterviewing, PendingShared, PendingToMakeUnsuccessful, AllShared
                return await ApplicationReviewViewAsync(editModel);
        }
    }


    [HttpGet("feedback", Name = RouteNames.ApplicationReviewFeedback_Get)]
    public async Task<IActionResult> ApplicationFeedback(ApplicationReviewRouteModel applicationReviewEditModel)
    {
        if (TempData[TempDataKeys.ApplicationReviewEditModel] is string model)
        {
            var applicationReviewEditViewModel = JsonConvert.DeserializeObject<ApplicationReviewEditModel>(model);
            var applicationReviewFeedbackViewModel =
                await orchestrator.GetApplicationReviewFeedbackViewModelAsync(applicationReviewEditViewModel);
            return View(applicationReviewFeedbackViewModel);
        }

        return RedirectToRoute(RouteNames.ApplicationReview_Get,
            new
            {
                applicationReviewEditModel.ApplicationReviewId, applicationReviewEditModel.VacancyId,
                applicationReviewEditModel.Ukprn
            });
    }

    [HttpPost("feedback", Name = RouteNames.ApplicationReviewFeedback_Post)]
    [Authorize(Policy = nameof(PolicyNames.HasContributorOrAbovePermission))]
    public async Task<IActionResult> ApplicationFeedback(ApplicationReviewFeedbackViewModel applicationReviewFeedbackEditModel)
    {
        if (!ModelState.IsValid)
        {
            var displayData = await orchestrator.GetApplicationReviewFeedbackViewModelAsync(
                applicationReviewFeedbackEditModel);

            applicationReviewFeedbackEditModel.Name = displayData.GetValueOrDefault("Name");
            applicationReviewFeedbackEditModel.FriendlyId = displayData.GetValueOrDefault("FriendlyId");

            return View(applicationReviewFeedbackEditModel);
        }

        var statusChangeModel = new ApplicationReviewStatusChangeModel
        {
            CandidateFeedback = applicationReviewFeedbackEditModel.CandidateFeedback,
            IsApplicationSharedByProvider = applicationReviewFeedbackEditModel.IsApplicationSharedByProvider,
            Outcome = applicationReviewFeedbackEditModel.Outcome,
            ApplicationReviewId = applicationReviewFeedbackEditModel.ApplicationReviewId,
            VacancyId = applicationReviewFeedbackEditModel.VacancyId,
            Ukprn = applicationReviewFeedbackEditModel.Ukprn,
        };

        var statusChangeInfo = await orchestrator.PostApplicationReviewStatusChangeModelAsync(
            statusChangeModel, User.ToVacancyUser());

        var routeValues = new
        {
            applicationReviewFeedbackEditModel.VacancyId,
            applicationReviewFeedbackEditModel.Ukprn
        };

        if (statusChangeInfo.ShouldMakeOthersUnsuccessful)
        {
            TempData.TryAdd(TempDataKeys.ApplicationReviewStatusInfoMessage, InfoMessages.ApplicationProviderUnsuccessfulHeader);
            return RedirectToRoute(RouteNames.ApplicationReviewsToUnsuccessful_Get, routeValues);
        }

        var isAllApplicationsHasOutcome = await orchestrator.IsAllApplicationReviewsHasOutcomeAsync(
            applicationReviewFeedbackEditModel.VacancyId);

        if (isAllApplicationsHasOutcome)
        {
            TempData.TryAdd(TempDataKeys.ArchiveVacancyInfoMessage, InfoMessages.VacancyApplicantsOutcomeNotified);
            return RedirectToRoute(RouteNames.ArchiveVacancy_Get, routeValues);
        }

        TempData.TryAdd(TempDataKeys.ApplicationReviewUnsuccessStatusInfoMessage, InfoMessages.ApplicationProviderUnsuccessfulHeader);
        return RedirectToRoute(RouteNames.VacancyManage_Get, routeValues);
    }

    [HttpGet("status", Name = RouteNames.ApplicationReviewConfirmation_Get)]
    public async Task<IActionResult> ApplicationStatusConfirmation(ApplicationReviewRouteModel applicationReviewEditModel)
    {
        if (TempData[TempDataKeys.ApplicationReviewEditModel] is string model)
        {
            var applicationReviewEditViewModel = JsonConvert.DeserializeObject<ApplicationReviewEditModel>(model);
            var applicationStatusConfirmationViewModel =
                await orchestrator.GetApplicationStatusConfirmationViewModelAsync(applicationReviewEditViewModel);
            return View(applicationStatusConfirmationViewModel);
        }

        return RedirectToRoute(RouteNames.ApplicationReview_Get,
            new
            {
                applicationReviewEditModel.ApplicationReviewId, applicationReviewEditModel.VacancyId,
                applicationReviewEditModel.Ukprn
            });
    }

    [HttpPost("status", Name = RouteNames.ApplicationReviewConfirmation_Post)]
    [Authorize(Policy = nameof(PolicyNames.HasContributorOrAbovePermission))]
    public async Task<IActionResult> ApplicationStatusConfirmation(ApplicationReviewStatusConfirmationEditModel editModel)
    {
        if (!ModelState.IsValid)
        {
            var vm = await orchestrator.GetApplicationStatusConfirmationViewModelAsync(editModel);
            return View(vm);
        }

        var routeValues = new { editModel.VacancyId, editModel.Ukprn };

        if (!editModel.CanNotifyCandidate)
            return RedirectToRoute(RouteNames.VacancyManage_Get, routeValues);

        var statusChangeInfo = await orchestrator.PostApplicationReviewStatusChangeModelAsync(
            editModel, User.ToVacancyUser());

        if (statusChangeInfo.ShouldMakeOthersUnsuccessful)
        {
            TempData[TempDataKeys.ApplicationReviewStatusInfoMessage] =
                InfoMessages.ApplicationReviewSingleSuccessStatusHeader;
            return RedirectToRoute(RouteNames.ApplicationReviewsToUnsuccessful_Get, routeValues);
        }

        if (await orchestrator.IsAllApplicationReviewsHasOutcomeAsync(editModel.VacancyId))
        {
            TempData[TempDataKeys.ArchiveVacancyInfoMessage] =
                InfoMessages.VacancyApplicantsOutcomeNotified;
            return RedirectToRoute(RouteNames.ArchiveVacancy_Get, routeValues);
        }

        if (editModel.Outcome == ApplicationReviewStatus.Successful)
        {
            TempData[TempDataKeys.ApplicationReviewSuccessStatusInfoMessage] =
                InfoMessages.ApplicationReviewSingleSuccessStatusHeader;
        }
        else
        {
            TempData[TempDataKeys.ApplicationReviewStatusInfoMessage] = string.Format(
                InfoMessages.ApplicationReviewStatusHeader,
                statusChangeInfo.CandidateName,
                editModel.Outcome?.ToString().ToLowerInvariant());
        }

        return RedirectToRoute(RouteNames.VacancyManage_Get, routeValues);
    }

    private void StoreEditModel(ApplicationReviewEditModel editModel) =>
        TempData[TempDataKeys.ApplicationReviewEditModel] = JsonConvert.SerializeObject(editModel);

    private async Task<IActionResult> ApplicationReviewViewAsync(ApplicationReviewEditModel editModel)
    {
        var vm = await orchestrator.GetApplicationReviewViewModelAsync(editModel);
        return View(vm.IsFaaV2Application 
                    ? ViewNames.ApplicationReviewV2 
                    : ViewNames.ApplicationReview, vm);
    }
}