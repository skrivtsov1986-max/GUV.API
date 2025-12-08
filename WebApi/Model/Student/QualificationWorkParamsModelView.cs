using Domain.Entities.Student;

namespace WebApi.Model.Student
{
    public class QualificationWorkParamsModelView : IQualificationWorkParams
    {
        /// <summary>
        /// ID работы
        /// </summary>
        public long DiplomaID { get; set; }

        /// <summary>
        /// ID студента
        /// </summary>
        public long DiplomaStudID { get; set; }
        

    }
}
