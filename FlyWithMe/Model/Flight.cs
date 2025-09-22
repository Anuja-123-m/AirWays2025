using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlyWithMe.Model
{
    public class Flight
    {
        public int FlightId { get; set; }
        public int FlightNumber { get; set; }
        public int DepPortId { get; set; }
        public DateTime DepDate { get; set; }
        public DateTime DepTime { get; set; }
        public int ArrPortId { get; set; }
        public DateTime ArrDate { get; set; }
        public DateTime ArrTime { get; set; }

    }
}
