using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_Session3OOP.Classes
{
    internal class StandardShipment:Shipment
    {
        public StandardShipment(string? TC, string? Des, double Wg, decimal DelF) : base(TC, Des, Wg, DelF)
        { }

        public override string PrintShipment()
        {
            return $"StandardShipment\n\n{base.PrintShipment()}";
        }
    }
}
