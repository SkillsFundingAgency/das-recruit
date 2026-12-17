using System;
using System.Collections.Generic;
using System.Linq;
using Esfa.Recruit.Provider.Web.RouteModel;
using Esfa.Recruit.Shared.Web.ViewModels.ApplicationReview;
using Esfa.Recruit.Vacancies.Client.Domain.Entities;

namespace Esfa.Recruit.Provider.Web.ViewModels.ApplicationReview;

public class ApplicationReviewViewModel : VacancyRouteModel
{
    public string VacancyTitle { get; set; }
    public string AddressLine1 { get; set; }
    public string AddressLine2 { get; set; }
    public string AddressLine3 { get; set; }
    public string AddressLine4 { get; set; }
    public ApplicationReviewDisabilityStatus DisabilityStatus { get; set; }
    public int EducationFromYear { get; set; }
    public string EducationInstitution { get; set; }
    public int EducationToYear { get; set; }
    public string Email { get; set; }
    public string FriendlyId { get; set; }
    public string Improvements { get; set; }
    public string HobbiesAndInterests { get; set; }
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Postcode { get; set; }
    public List<QualificationViewModel> Qualifications { get; set; }
    public List<QualificationGroup> QualificationGroups => BuildQualificationGroups();
    public List<string> Skills { get; set; }
    public ApplicationReviewStatus? Status { get; set; }
    public string Strengths { get; set; }
    public string Support { get; set; }
    public List<TrainingCoursesViewModel> TrainingCourses { get; set; }
    public List<WorkExperienceViewModel> WorkExperiences { get; set; }
    public ApprenticeshipTypes? ApprenticeshipType { get; set; } = ApprenticeshipTypes.Standard;

    public bool HasNoQualifications => !Qualifications.Any();
    public bool HasNoTrainingCourses => !TrainingCourses.Any();
    public bool HasNoWorkExperience => !WorkExperiences.Any();
    public bool HasSkills => Skills.Any();
    public bool HasNoSkills => !HasSkills;
    public bool HasNoSupportRequirements => string.IsNullOrWhiteSpace(Support);
    public bool CanNotChangeOutcome => Status is ApplicationReviewStatus.Successful or ApplicationReviewStatus.Unsuccessful;
    public bool CanChangeOutcome => !CanNotChangeOutcome;
    public bool IsStatusEmployerUnsuccessful => Status == ApplicationReviewStatus.EmployerUnsuccessful;
    public bool IsStatusEmployerInterviewing => Status == ApplicationReviewStatus.EmployerInterviewing;
    public bool ShowDisabilityStatusAlert => DisabilityStatus == ApplicationReviewDisabilityStatus.Yes;
    public bool IsApplicationUnsuccessful => Status == ApplicationReviewStatus.Unsuccessful;
    public bool IsApplicationSuccessful => Status == ApplicationReviewStatus.Successful;


    public ApplicationReviewStatus? Outcome { get; set; }
    public string CandidateFeedback { get; set; }
    public string EmployerFeedback { get; set; }

    public IList<string> OrderedFieldNames => new List<string>
    {
        nameof(Outcome)
    };

    public Guid ApplicationReviewId { get; set; }
    public string AdditionalQuestionAnswer1 { get; set; }
    public string AdditionalQuestionAnswer2 { get; set; }
    public string AdditionalQuestion1 { get; set; }
    public string AdditionalQuestion2 { get; set; }
    public bool HasAdditionalQuestions => !string.IsNullOrEmpty(AdditionalQuestion1) || !string.IsNullOrEmpty(AdditionalQuestion2);
    public bool HasAdditionalSecondQuestion => !string.IsNullOrEmpty(AdditionalQuestion2);
    public bool CanShowRadioButtonReview => Status == ApplicationReviewStatus.New;
    public bool CanShowRadioButtonShared => Status is ApplicationReviewStatus.New or ApplicationReviewStatus.InReview;
    public bool CanShowRadioButtonInterviewing => Status is ApplicationReviewStatus.New or ApplicationReviewStatus.InReview or ApplicationReviewStatus.Shared or ApplicationReviewStatus.EmployerInterviewing or ApplicationReviewStatus.EmployerUnsuccessful;
    public string WhatIsYourInterest { get; set; }
    public List<WorkExperienceViewModel> Jobs { get; set; }
    public bool IsFaaV2Application { get; set; }
    public bool HasNoJobs => !Jobs.Any();
    public bool IsFoundation { get; set; }
    public List<string> CandidateAppliedLocations { get; set; } = [];
    public bool CanShowCandidateAppliedLocations => CandidateAppliedLocations != null && CandidateAppliedLocations.Any();
    public List<string> AppliedLocations => CandidateAppliedLocations;

    public List<QualificationTypeDisplay> QualificationTypes =>
    [
        new() { Order = 1, QualificationType = "Degree", HeaderName = "Degree", IsMultiAdd = false, CanShowLevel = false, ShouldDisplayAdditionalInformationField= true },
        new() { Order = 1, QualificationType = "Apprenticeship", HeaderName = "Apprenticeship", IsMultiAdd = false, CanShowLevel = false, ShouldDisplayAdditionalInformationField= true},
        new() { Order = 1, QualificationType = "A Level", HeaderName = "A Levels", IsMultiAdd = true , CanShowLevel = false, ShouldDisplayAdditionalInformationField= false},
        new() { Order = 1, QualificationType = "AS Level", HeaderName = "AS Levels", IsMultiAdd = true  , CanShowLevel = false, ShouldDisplayAdditionalInformationField= false},
        new() { Order = 1, QualificationType = "T Level", HeaderName = "T Level", IsMultiAdd = false  , CanShowLevel = false, ShouldDisplayAdditionalInformationField= false},
        new() { Order = 1, QualificationType = "BTEC", HeaderName = "BTEC", IsMultiAdd = false  , CanShowLevel = true, ShouldDisplayAdditionalInformationField= false},
        new() { Order = 1, QualificationType = "GCSE", HeaderName = "GCSEs", IsMultiAdd = true  , CanShowLevel = false, ShouldDisplayAdditionalInformationField= false},
        new() { Order = 1, QualificationType = "Other", HeaderName = "Other", IsMultiAdd = false  , CanShowLevel = false, ShouldDisplayAdditionalInformationField= true}
    ];

    public class QualificationTypeDisplay
    {
        public int Order { get; set; }
        public string QualificationType { get; set; }
        public string HeaderName { get; set; }
        public bool IsMultiAdd { get; set; }
        public bool CanShowLevel { get; set; }
        public bool ShouldDisplayAdditionalInformationField { get; set; }
    }
    public List<QualificationGroup> BuildQualificationGroups()
    {
        var qualificationsByType = Qualifications
            .ToLookup(q => q.QualificationType, StringComparer.OrdinalIgnoreCase);

        var groups = new List<QualificationGroup>();

        foreach (var type in QualificationTypes.OrderBy(t => t.Order))
        {
            var matching = qualificationsByType[type.QualificationType].ToList();

            if (matching.Count == 0)
            {
                continue;
            }

            if (type.IsMultiAdd)
            {
                groups.Add(MapGroup(type, matching));
            }
            else
            {
                groups.AddRange(matching.Select(q => MapGroup(type, [q])));
            }
        }

        return groups;
    }

    private static QualificationGroup MapGroup(QualificationTypeDisplay qualificationType, IEnumerable<QualificationViewModel> qualifications) =>
        new()
        {
            DisplayName = qualificationType.HeaderName,
            QualificationType = qualificationType.QualificationType,
            ShowAdditionalInformation = qualificationType.ShouldDisplayAdditionalInformationField,
            AllowMultipleAdd = qualificationType.IsMultiAdd,
            ShowLevel = qualificationType.CanShowLevel,
            Qualifications =
            [
                .. qualifications
                    .OrderBy(q => q.QualificationOrder)
                    .Select(q => new QualificationViewModel
                    {
                        Subject = GetDisplaySubject(q.Subject),
                        Grade = q.Grade,
                        AdditionalInformation = q.AdditionalInformation,
                        IsPredicted = q.IsPredicted,
                        QualificationOrder = q.QualificationOrder
                    })
            ]
        };

    // Subjects can arrive as "code|name"; show the name segment.
    private static string GetDisplaySubject(string subject)
    {
        var firstPipe = subject.IndexOf('|');
        if (firstPipe < 0)
        {
            return subject;
        }

        var rest = subject.AsSpan(firstPipe + 1);
        var secondPipe = rest.IndexOf('|');

        return (secondPipe < 0 ? rest : rest[..secondPipe]).ToString();
    }

    public class QualificationGroup
    {
        public string QualificationType { get; set; }
        public string DisplayName { get; set; }
        public List<QualificationViewModel> Qualifications { get; set; } = [];
        public bool AllowMultipleAdd { get; set; }
        public bool ShowAdditionalInformation { get; set; }
        public bool? ShowLevel { get; set; }
    }
}