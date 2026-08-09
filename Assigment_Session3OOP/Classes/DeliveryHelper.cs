using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_Session3OOP.Classes
{
    internal class DeliveryHelper
    {
       public string PrintShipmentDetails(Shipment shipment)
        {
            return shipment.PrintShipment();
        }
    }
}
