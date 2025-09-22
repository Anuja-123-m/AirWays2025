using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlyWithMe.ViewModel
{
    public class FlightDTO
    {
        public int FlightId { get; set; }
        public int FlightNumber { get; set; }
        public int DepCity { get; set; }
        public int ArrCity { get; set; }
        public DateTime DepTime { get; set; }
        public DateTime ArrTime { get; set; }
        public DateTime DepDate { get; set; }
        public DateTime ArrDate { get; set; }
    }
}
