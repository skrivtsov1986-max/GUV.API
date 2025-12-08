using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Dictionary
{
    /// <summary>
    /// Формы обучения
    /// </summary>
    public interface IFormOfEducation
    {
        int edu_form_id { get; set; }
        string edu_form_name { get; set; }
        string edu_form_abbr { get; set; }

    }
}
