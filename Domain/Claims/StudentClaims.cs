using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Claims
{
    /// <summary>
    /// Студенты
    /// </summary>
    public enum StudentClaims
    {
        /// <summary>
        /// Приказы
        /// </summary>
        Order, 

        /// <summary>
        /// Оценки
        /// </summary>
        Mark,
        /// <summary>
        /// КР / ВКР
        /// КР - Курсовая работа 
        /// ВКР - Выпускная квалификационная работа
        /// </summary>
        QualificationWorks,

        /// <summary>
        /// Отпуск
        /// </summary>
        Vacation,

        /// <summary>
        /// Льготы
        /// </summary>
        Benefit,

        /// <summary>
        /// Иностранные языки студентов
        /// </summary>
        StudFogeignLanguages,

        /// <summary>
        /// Документы об образовании студентов
        /// </summary>
        EducationDocument,

        /// <summary>
        /// Рейтинг студентов
        /// </summary>
        Rating,

        /// <summary>
        /// Список студентов
        /// </summary>
        Student,


        /// <summary>
        /// Группы инвалидности
        /// </summary>
        DisabilityGroup
    }
}
