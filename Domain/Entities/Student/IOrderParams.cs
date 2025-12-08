using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Student
{
    public interface IOrderParams
    {
        public long OrderID { get; set; }
        public string OrderDocNumber { get; set; }
        public long OrderStudId { get; set; }
        public string OrderStudUns { get; set; }


    }
}
