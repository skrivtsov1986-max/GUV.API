using Domain.Entities.Student;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsSql.Repositories.Classes.Student
{
    public  class DisabilityGroup : IDisabilityGroup
    {

        /// <summary>
        /// Уникальный идентификатор записи
        /// </summary>
        public long inv_group_id { get; set; }
        /// <summary>
        /// Код группы инвалидности
        /// </summary>
        public string inv_group_code { get; set; } = string.Empty;
        /// <summary>
        /// Наименование
        /// </summary>
        public string inv_group_name { get; set; } = string.Empty;
    }
}
