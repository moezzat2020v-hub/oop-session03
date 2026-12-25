using System;
using System.Collections.Generic;
using System.Text;

namespace Ass_Opp_02
{
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode) : base(trackingCode) { }
    }
}
