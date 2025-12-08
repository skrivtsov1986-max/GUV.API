namespace WebApi.Model.Student
{
    public class EducationDocumentViewModel
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long edu_doc_id { get; set; }
        /// <summary>
        /// ссылка на студента
        /// </summary>
        public long edu_doc_stud_id { get; set; }
        /// <summary>
        /// рег.номер студента
        /// </summary>
        public string edu_doc_stud_uns { get; set; }

        /// <summary>
        /// ФИО студента
        /// </summary>
        public string edu_doc_stud_fio { get; set; }
        /// <summary>
        /// тип документа об образовании
        /// </summary>
        public string edu_doc_type { get; set; }

        /// <summary>
        /// серия документа об образовании
        /// </summary>
        public string edu_doc_series { get; set; }
        /// <summary>
        /// номер документа об образовании
        /// </summary>
        public string edu_doc_number { get; set; }
        /// <summary>
        /// дата выдачи документа об образовании
        /// </summary>
        public DateTime? edu_doc_date { get; set; }
        /// <summary>
        /// организация выдавшая документ об образовании
        /// </summary>
        public string edu_doc_organisation { get; set; }
        /// <summary>
        /// страна в которой получен документ об образовании
        /// </summary>
        public string edu_doc_country { get; set; }
    }
}
