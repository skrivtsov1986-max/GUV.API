using Domain.Entities.Student;

namespace WebApi.Model.Student
{
    public class StudentParamsModelView : IStudentParams
    {
        /// <summary>
        /// ID студента
        /// </summary>
        public long StudentId { get; set; }
        /// <summary>
        /// ID персоны
        /// </summary>
        public long StudentPersonId { get; set; }
        /// <summary>
        /// рег. номер студента
        /// </summary>
        public string StudentUNS { get; set; } = "";
        /// <summary>
        /// Номер группы
        /// </summary>
        public string StudentGroupNumber { get; set; } = "";

    }
}
