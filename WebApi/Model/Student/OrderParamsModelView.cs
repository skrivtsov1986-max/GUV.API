using Domain.Entities.Student;

namespace WebApi.Model.Student
{
    public class OrderParamsModelView : IOrderParams
    {
        /// <summary>
        /// Id приказа
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// Номер приказа
        /// </summary>
        public string OrderDocNumber { get; set; } = "";
        /// <summary>
        /// ID студента
        /// </summary>
        public long OrderStudId { get; set; }
        /// <summary>
        /// Таб. номер студента
        /// </summary>
        public string OrderStudUns { get; set; } = "";

    }
}
