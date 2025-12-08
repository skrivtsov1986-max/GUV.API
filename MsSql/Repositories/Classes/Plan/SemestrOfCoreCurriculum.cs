using Domain.Entities.Plan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsSql.Repositories.Classes.Plan
{
    internal class SemestrOfCoreCurriculum : ISemesterOfCoreCurriculum
    {
        /// <summary>
        ///  уникальный идентификатор записи
        /// </summary>
        public long bup_semester_id { get; set; }
        /// <summary>
        /// ссылка на БУП
        /// </summary>
        public long bup_semester_bup_id { get; set; }

        /// <summary>
        /// номер БУПа
        /// </summary>
        public string bup_semester_bup_number { get; set; }

        /// <summary>
        /// сезон семестра(1: осень, 2: весна)
        /// </summary>
        public int bup_semester_season { get; set; }

        /// <summary>
        /// номер семестра
        /// </summary>
        public int bup_semester_number { get; set; }

        /// <summary>
        /// дата начала семестра
        /// </summary>
        public DateTime? bup_semester_date_beg { get; set; }

        /// <summary>
        /// дата окончания семестра
        /// </summary>
        public DateTime? bup_semester_date_end { get; set; }

        /// <summary>
        /// курс семестра
        /// </summary>
        public  int bup_semester_course { get; set; }
        /// <summary>
        /// дата начала курса
        /// </summary>
        public DateTime? bup_semester_course_date_beg { get; set; }
        /// <summary>
        /// дата окончания курса
        /// </summary>
        public DateTime? bup_semester_course_date_end { get; set; }
    }
}
