using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Student
{
    public interface IRatingParams
    {
  
        public long  StudentId { get; set; }

        public float RatingFrom { get; set; }

        public float RatingTo { get; set; }

    }
}
