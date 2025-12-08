using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Claims
{
    public static class ClaimsHelper
    {

        static ClaimsHelper()
        {
            _dictionaryClaims = generateDictionaryClaims("0");
            _studentClaims = generateStudentClaims("0");
            _planClaims = generatePlanClaims("0");

        }
        private static IEnumerable<Claim> generateDictionaryClaims(string? defaultValue_ = null)
        {
            var claims = new List<Claim>();
            claims.Add(new Claim($"{EntityClaims.Dictionary}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.FormOfEducation}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.Faculty}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.Chair}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.Speciality}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.Specialization}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.ForeignLanguage}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.Group}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.Discipline}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.KindOfWork}", defaultValue_));
            return claims;
        }

        private static IEnumerable<Claim> generateStudentClaims(string? defaultValue_ = null)
        {
            var claims = new List<Claim>();
            claims.Add(new Claim($"{EntityClaims.Student}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.Order}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.Mark}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.QualificationWorks}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.Vacation}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.Benefit}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.StudFogeignLanguages}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.EducationDocument}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.Rating}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.Student}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.DisabilityGroup}", defaultValue_));
            return claims;
        }

        private static IEnumerable<Claim> generatePlanClaims(string? defaultValue_ = null)
        {
            var claims = new List<Claim>();
            claims.Add(new Claim($"{EntityClaims.Plan}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Plan}_{PlanClaims.CoreCurriculum}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Plan}_{PlanClaims.WorkingCurriculum}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Plan}_{PlanClaims.DisciplineOfCoreCurriculum}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Plan}_{PlanClaims.GroupOfCoreCurriculum}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Plan}_{PlanClaims.SemesterOfCoreCurriculum}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Plan}_{PlanClaims.CompetenceOfCoreCurriculum}", defaultValue_));
            claims.Add(new Claim($"{EntityClaims.Plan}_{PlanClaims.LecturerOfCoreCurriculum}", defaultValue_));
            return claims;
        }


        public static IEnumerable<Claim> GetDictionaries() => _dictionaryClaims;
        public static IEnumerable<Claim> GetPlans() => _planClaims;
        public static IEnumerable<Claim> GetStudents() => _studentClaims;

        private static IEnumerable<Claim> _dictionaryClaims = new List<Claim>();
        private static IEnumerable<Claim> _planClaims = new List<Claim>();
        private static IEnumerable<Claim> _studentClaims = new List<Claim>();
    }
}
