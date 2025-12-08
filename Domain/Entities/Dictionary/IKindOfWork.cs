using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Dictionary
{
    /// <summary>
    /// Вид работ
    /// </summary>
    public interface IKindOfWork
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        long kind_of_work_id { get; set; }
        /// <summary>
        /// код вида работ
        /// </summary>
        string kind_of_work_code { get; set; }
        /// <summary>
        /// наименование вида работ
        /// </summary>
        string kind_of_work_name { get; set; }
        /// <summary>
        /// аббревиатура вида работ
        /// </summary>
        string kind_of_work_abbr { get; set; }
    }
}
