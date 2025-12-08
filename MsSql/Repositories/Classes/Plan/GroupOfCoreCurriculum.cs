using Domain.Entities.Plan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsSql.Repositories.Classes.Plan
{
    /// <summary>
    /// Группа БУПа
    /// </summary>
    public class GroupOfCoreCurriculum : IGroupOfCoreCurriculum
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long bup_studgroup_id { get; set; }
        /// <summary>
        /// ссылка на БУП
        /// </summary>
        public long bup_studgroup_bup_id { get; set; }
        /// <summary>
        /// номер БУПа
        /// </summary>
        public string bup_studgroup_bup_number { get; set; } = string.Empty;
        /// <summary>
        /// ссылка на академическую группу
        /// </summary>
        public long bup_studgroup_group_id { get; set; }
        /// <summary>
        /// номер академической группы
        /// </summary>
        public string bup_studgroup_group_number { get; set; } = string.Empty;
        /// <summary>
        /// наименование академической группы
        /// </summary>
        public string bup_studgroup_group_name { get; set; } = string.Empty;
    }
}
