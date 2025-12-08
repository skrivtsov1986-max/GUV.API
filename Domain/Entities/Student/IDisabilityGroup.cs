using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Student
{
    public interface IDisabilityGroup
    {
        /// <summary>
        /// Уникальный идентификатор записи
        /// </summary>
        long inv_group_id { get; set; }
        /// <summary>
        /// Код группы инвалидности
        /// </summary>
        string inv_group_code { get; set; }
        /// <summary>
        /// Наименование
        /// </summary>
        string inv_group_name { get; set; }
    }
}
