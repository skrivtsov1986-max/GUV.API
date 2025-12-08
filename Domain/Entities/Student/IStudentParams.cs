using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Student
{
    public interface IStudentParams
    {
  
        public long  StudentId { get; set; }
        public long StudentPersonId { get; set; }
        public string StudentUNS { get; set; }
        public string StudentGroupNumber { get; set; }

    }
}
