using Domain.Entities.Student;

namespace WebApi.Model.Student
{
    public class MarksParamsModelView : IMarksParams
    {
        /// <summary>
        /// Год ведомости
        /// </summary>
        public int ListYear { get; set; }

    }
}
