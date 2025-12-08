using Domain.Entities.Student;

namespace WebApi.Model.Student
{
    public class RatingParamsModelView : IRatingParams
    {
        /// <summary>
        /// ID студента
        /// </summary>
        public long StudentId {  get; set; }
        /// <summary>
        /// Рейтинг студента rating_value от 
        /// </summary>
        public float RatingFrom { get; set; }
        /// <summary>
        /// Рейтинг студента rating_value до
        /// </summary>
        public float RatingTo { get; set; }

    }
}
