using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.Dictionary;


namespace Domain.Entities.Dictionary
{
    /// <summary>
    /// Направления подготовки/специальности
    /// specialty_id -- уникальный идентификатор записи
    /// specialty_code -- код
    /// specialty_name -- наименование направления/специальности
    /// specialty_abbr -- аббревиатура направления/специальности
    /// specialty_name_eng -- наименование направления/специальности на английском
    /// specialty_type -- тип элемента(0-нет, 1-специальность, 2-направление, 3-УГС, 4-группа научных специальностей)
    /// specialty_edu_level_id -- код уровня образования 0-Высшее образование - специалитет, 
    /// specialty_parent_id -- родительский элемент
    /// </summary>
    public class Speciality : ISpeciality
    {
        public long specialty_id { get; set; }
        public string specialty_code { get; set; } = "";
        public string specialty_name { get; set; } ="";
        public string specialty_abbr { get; set; } = "";
        public string specialty_name_eng { get; set; } = "";
        public string specialty_type { get; set; } = "";
        public short specialty_edu_level_id { get; set; }
        public long specialty_parent_id { get; set; }

        public long specialty_is_archived { get; set; }

    }
}
