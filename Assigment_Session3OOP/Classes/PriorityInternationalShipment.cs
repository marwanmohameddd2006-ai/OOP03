using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_Session3OOP.Classes
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string? TC, string? Des, double Wg, decimal DelF, string? descoun, decimal custfee) : base(TC, Des, Wg, DelF, descoun, custfee)
        {}

        public sealed override string GenerateCustomsReport()
        {
            return base.GenerateCustomsReport();
        }

    }
}
