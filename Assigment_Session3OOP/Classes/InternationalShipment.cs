using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_Session3OOP.Classes
{
    internal class InternationalShipment : Shipment
    {
        #region Attributes
        private string? destinationcountry;
        private decimal customsfee;
        #endregion

        #region Constructors
        public InternationalShipment(string? TC, string? Des, double Wg, decimal DelF, string? descoun, decimal custfee) : base(TC, Des, Wg, DelF)
        { CustomsFee = custfee; DestinationCountry = descoun!; }

        #endregion

        #region properites
        public string? DestinationCountry
        {
            get { return destinationcountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException("Inviled");
                }
                destinationcountry = value;
            }
        }
        public decimal CustomsFee
        {
            get { return customsfee; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Inviled Value");
                }
                customsfee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return (base.EstimatedCost + CustomsFee); }
        }
        #endregion

        #region Method
        //public override string ToString()
        //{

        //    return $"{base.ToString()}\nDestinationCountry: {DestinationCountry}\nCustomsFee: {CustomsFee}";
        //} 

        public override string PrintShipment()
        {
            return $"InternationalShipment\n\n{base.PrintShipment()}\nDestinationCountry: {DestinationCountry}\nCustomsFee: {CustomsFee}";
        }

        public virtual string GenerateCustomsReport()
        {
            return $"CustomsReport";
        }
      
       
        #endregion
    }
}
