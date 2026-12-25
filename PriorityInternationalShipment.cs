using System;
using System.Collections.Generic;
using System.Text;

namespace Ass_Opp_02
{
    public sealed class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string code, string desc, decimal weight, decimal fee, DeliveryAddress addr, string country, decimal customsFee)
            : base(code, desc, weight, fee, addr, country, customsFee) { }

        public sealed override void GenerateCustomsReport() => Console.WriteLine($"Priority customs report for {TrackingCode}");
    }
}
