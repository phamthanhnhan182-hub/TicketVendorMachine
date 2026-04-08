using System;
using System.Collections.Generic;
using System.Text;

namespace TicketVendorMachine.Models
{
    public class Destination
    {
        public int DestinationID { get; set; }
        public string DestinationName { get; set; }
        public decimal Fare { get; set; }

        public override string ToString()
        {
            return DestinationName;
        }
    }
}
