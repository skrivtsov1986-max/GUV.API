using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.Dictionary;

namespace MsSql.Repositories.Classes.Dictionary
{
    /// <summary>
    /// Формы обучения
    /// </summary>
    public class FormOfEducation : IFormOfEducation
    {
        /// <summary>
        /// ID формы обучения
        /// </summary>
        public int edu_form_id { get; set; }
        public string edu_form_name { get; set; } = "";
        public string edu_form_abbr { get; set; } = "";
    }
}
