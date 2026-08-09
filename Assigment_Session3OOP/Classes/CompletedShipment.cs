using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_Session3OOP.Classes
{
    internal sealed class CompletedShipment:Shipment
    {
        public CompletedShipment(string? TC, string? Des, double Wg, decimal DelF) : base(TC, Des, Wg, DelF)
        { }
    }
}
