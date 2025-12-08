using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Plan
{
    /// <summary>
    /// Группа БУПа
    /// </summary>
    public interface IGroupOfCoreCurriculum
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        long bup_studgroup_id { get; set; }
        /// <summary>
        /// ссылка на БУП
        /// </summary>
        long bup_studgroup_bup_id { get; set; }
        /// <summary>
        /// номер БУПа
        /// </summary>
        string bup_studgroup_bup_number   { get; set; }
        /// <summary>
        /// ссылка на академическую группу
        /// </summary>
        long bup_studgroup_group_id { get; set;  }
        /// <summary>
        /// номер академической группы
        /// </summary>
        string bup_studgroup_group_number { get; set; }
        /// <summary>
        /// наименование академической группы
        /// </summary>
        string bup_studgroup_group_name { get; set; }

    }
}
