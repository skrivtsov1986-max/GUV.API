using Domain.Claims;
using Domain.Entities.Plan;

namespace WebApi.Defaults
{
    public static class PolicySettings
    {
        #region dictionary
        //Dictionary
        public const string RequireDictionary = "RequireDictionary";
        public const string RequireFormOfEducation = "RequireFormOfEducation";
        public const string RequireFaculty = "RequireFaculty";
        public const string RequireChair = "RequireChair";
        public const string RequireSpeciality = "RequireSpeciality";
        public const string RequireSpecialization = "RequireSpecialization";
        public const string RequireForeignLanguage = "RequireForeignLanguage";
        public const string RequireGroup = "RequireGroup";
        public const string RequireDiscipline = "RequireDiscipline";
        public const string RequireKindOfWork = "RequireKindOfWork";
        #endregion


        #region student
        //Student
        public const string RequireStudent = "RequireStudent";
        public const string RequireRating = "RequireRating";
        public const string RequireStudentStudent = "RequireStudentStudent";
        public const string RequireStudentMark = "RequireStudentMark";
        public const string RequireStudentOrder = "RequireStudentOrder";
        public const string RequireStudentQualificationWork = "RequireStudentQualificationWork";
        public const string RequireStudentStudFogeignLanguages = "RequireStudentStudFogeignLanguages";
        public const string RequireStudentVacations = "RequireStudentVacations";
        public const string RequireStudentBenefits = "RequireStudentBenefits";
        public const string RequireStudentDisabilityGroups = "RequireStudentDisabilityGroups";
        public const string RequireStudentEducationDocuments = "RequireStudentEducationDocuments";

        #endregion

        #region plan
        //Plan
        /// <summary>
        /// Планы
        /// </summary>
        public const string RequirePlan = "RequirePlan";
        /// <summary>
        /// Базовые учебные планы (БУП)
        /// </summary>
        public const string RequirePlanCoreCurriculum = "RequirePlanCoreCurriculum";
        /// <summary>
        /// Рабочие учебные планы (РУП)
        /// </summary>
        public const string RequirePlanWorkingCurriculum = "RequirePlanWorkingCurriculum";
        /// <summary>
        /// Дисциплины БУП
        /// </summary>
        public const string RequirePlanDisciplineCore = "RequirePlanDisciplineCore";

        /// <summary>
        /// Академ группы для БУП
        /// </summary>
        public const string RequirePlanGroupCore = "RequirePlanGroupCore";


        /// <summary>
        /// Компетенции БУП
        /// </summary>
        public const string RequirePlanCompetenceOfCore = "RequirePlanCompetenceOfCore";

        /// <summary>
        /// Семестры БУП
        /// </summary>
        public const string RequirePlanSemesterOfCore = "RequirePlanSemesterOfCore";

        /// <summary>
        /// Дисциплины БУП
        /// </summary>
        public const string RequirePlanDisciplineOfCore = "RequirePlanDisciplineOfCore";
        #endregion

        public static void AddDictionaryPolicies(this IServiceCollection service_)
        {
            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireDictionary, policy =>
                    policy.RequireClaim($"{EntityClaims.Dictionary}", "1")); // Requires a claim named "Dictionary" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireFormOfEducation, policy =>
                    policy.RequireClaim($"{EntityClaims.Dictionary}_{DictionaryClaims.FormOfEducation}", "1")); // Requires a claim named "Dictionary_FormOfEducation" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireFaculty, policy =>
                    policy.RequireClaim($"{EntityClaims.Dictionary}_{DictionaryClaims.Faculty}", "1")); // Requires a claim named "Dictionary_Faculty" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireChair, policy =>
                    policy.RequireClaim($"{EntityClaims.Dictionary}_{DictionaryClaims.Chair}", "1")); // Requires a claim named "Dictionary_Chair" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireSpeciality, policy =>
                    policy.RequireClaim($"{EntityClaims.Dictionary}_{DictionaryClaims.Speciality}", "1")); // Requires a claim named "Dictionary_Speciality" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireSpecialization, policy =>
                    policy.RequireClaim($"{EntityClaims.Dictionary}_{DictionaryClaims.Specialization}", "1")); // Requires a claim named "Dictionary_Specialization" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireForeignLanguage, policy =>
                    policy.RequireClaim($"{EntityClaims.Dictionary}_{DictionaryClaims.ForeignLanguage}", "1")); // Requires a claim named "Dictionary_ForeignLanguage" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireGroup, policy =>
                    policy.RequireClaim($"{EntityClaims.Dictionary}_{DictionaryClaims.Group}", "1")); // Requires a claim named "Dictionary_Group" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireDiscipline, policy =>
                    policy.RequireClaim($"{EntityClaims.Dictionary}_{DictionaryClaims.Discipline}", "1")); // Requires a claim named "Dictionary_Discipline" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireKindOfWork, policy =>
                    policy.RequireClaim($"{EntityClaims.Dictionary}_{DictionaryClaims.KindOfWork}", "1")); // Requires a claim named "Dictionary_KindOfWork" with value "1"
            });

        }

        public static void AddStudentPolicies(this IServiceCollection service_)
        {
            
            //Student
            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireStudent, policy =>
                    policy.RequireClaim($"{EntityClaims.Student}", "1")); // Requires a claim named "Student" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireRating, policy =>
                    policy.RequireClaim($"{EntityClaims.Student}_{StudentClaims.Rating}", "1")); // Requires a claim named "Student_Rating" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireStudentStudent, policy =>
                    policy.RequireClaim($"{EntityClaims.Student}_{StudentClaims.Student}", "1")); // Requires a claim named "Student_Student" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireStudentMark, policy =>
                    policy.RequireClaim($"{EntityClaims.Student}_{StudentClaims.Mark}", "1")); // Requires a claim named "Student_Mark" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireStudentOrder, policy =>
                    policy.RequireClaim($"{EntityClaims.Student}_{StudentClaims.Order}", "1")); // Requires a claim named "Student_Order" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireStudentQualificationWork, policy =>
                    policy.RequireClaim($"{EntityClaims.Student}_{StudentClaims.QualificationWorks}", "1")); // Requires a claim named "Student_QualificationWorks" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireStudentStudFogeignLanguages, policy =>
                    policy.RequireClaim($"{EntityClaims.Student}_{StudentClaims.StudFogeignLanguages}", "1")); // Requires a claim named "Student_StudFogeignLanguages" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireStudentVacations, policy =>
                    policy.RequireClaim($"{EntityClaims.Student}_{StudentClaims.Vacation}", "1")); // Requires a claim named "Student_Vacation" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireStudentBenefits, policy =>
                    policy.RequireClaim($"{EntityClaims.Student}_{StudentClaims.Benefit}", "1")); // Requires a claim named "Student_Benefit" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireStudentDisabilityGroups, policy =>
                    policy.RequireClaim($"{EntityClaims.Student}_{StudentClaims.DisabilityGroup}", "1")); // Requires a claim named "Student_DisabilityGroup" with value "1"
            });
            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequireStudentEducationDocuments, policy =>
                    policy.RequireClaim($"{EntityClaims.Student}_{StudentClaims.EducationDocument}", "1")); // Requires a claim named "Student_EducationDocument" with value "1"
            });


        }

        public static void AddPlanPolicies(this IServiceCollection service_)
        {


            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequirePlan, policy =>
                    policy.RequireClaim($"{EntityClaims.Plan}", "1")); // Requires a claim named "Plan" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequirePlanCoreCurriculum, policy =>
                    policy.RequireClaim($"{EntityClaims.Plan}_{PlanClaims.CoreCurriculum}", "1")); // Requires a claim named "Plan_CoreCurriculum" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequirePlanWorkingCurriculum, policy =>
                    policy.RequireClaim($"{EntityClaims.Plan}_{PlanClaims.WorkingCurriculum}", "1")); // Requires a claim named "Plan_WorkingCurriculum" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequirePlanWorkingCurriculum, policy =>
                    policy.RequireClaim($"{EntityClaims.Plan}_{PlanClaims.DisciplineOfCoreCurriculum}", "1")); // Requires a claim named "Plan_WorkingCurriculum" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequirePlanGroupCore, policy =>
                    policy.RequireClaim($"{EntityClaims.Plan}_{PlanClaims.GroupOfCoreCurriculum}", "1")); // Requires a claim named "Plan_GroupOfCoreCurriculum" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequirePlanCompetenceOfCore, policy =>
                    policy.RequireClaim($"{EntityClaims.Plan}_{PlanClaims.CompetenceOfCoreCurriculum}", "1")); // Requires a claim named "Plan_CompetenceOfCoreCurriculum" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequirePlanSemesterOfCore, policy =>
                    policy.RequireClaim($"{EntityClaims.Plan}_{PlanClaims.SemesterOfCoreCurriculum}", "1")); // Requires a claim named "Plan_SemesterOfCoreCurriculum" with value "1"
            });

            service_.AddAuthorization(options =>
            {
                options.AddPolicy(RequirePlanDisciplineOfCore, policy =>
                    policy.RequireClaim($"{EntityClaims.Plan}_{PlanClaims.DisciplineOfCoreCurriculum}", "1")); // Requires a claim named "Plan_DisciplineOfCoreCurriculum" with value "1"
            });

        }

    }
}
