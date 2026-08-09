using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_Session3OOP.Classes
{
    internal class ExpressShipment:Shipment
    {

        #region Attrbiutes
        private decimal extra_fee;
        #endregion

        #region Constructor
        public ExpressShipment(string? TC, string? Des, double Wg, decimal DelF, decimal exfe) : base(TC, Des, Wg, DelF)
        { ExtraFeey = exfe; }
        #endregion

        #region Properites
        public decimal ExtraFeey
        {
            get { return extra_fee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("inviled Value");

                extra_fee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get { return (base.EstimatedCost + ExtraFeey); }
        }
        #endregion

        #region Method
        //public override string ToString()
        //{

        //    return $"{base.ToString()}\n ExtraFee: {ExtraFeey}";
        //}

        public override string PrintShipment()
        {
            return $"ExpressShipment\n\n{base.PrintShipment()}\nExtraFee: {ExtraFeey}";
        }
        #endregion
    }
}
